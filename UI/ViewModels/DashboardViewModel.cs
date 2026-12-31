using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Database;
using PersFinanceManager.Models;
using PersFinanceManager.Models.Dashboard;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the dashboard page.
    /// </summary>
    public sealed partial class DashboardViewModel : DatabaseViewModel
    {
        private BudgetDetails _details = new();

        /// <summary>
        /// The part that is displayed in detail, or <see langword="null"/> for the overview.
        /// </summary>
        private BudgetNodeKey? _focus;

        private bool _isShowingAll;

        //   ---   Properties   ---

        /// <summary>
        /// Gets the income and everything it is used for.
        /// </summary>
        [ObservableProperty]
        public partial BudgetGraph Graph { get; private set; } = BudgetGraph.Empty;

        /// <summary>
        /// Gets the overview and the parts that lead to the displayed one.
        /// </summary>
        [ObservableProperty]
        public partial IReadOnlyList<DashboardPathItem> Path { get; private set; } = [];

        [ObservableProperty]
        public partial string MonthlyLeftover { get; private set; } = "";

        [ObservableProperty]
        public partial string YearlyLeftover { get; private set; } = "";

        [ObservableProperty]
        public partial bool IsLeftoverNegative { get; private set; }

        [ObservableProperty]
        public partial bool IsBreakdownVisible { get; private set; }

        /// <summary>
        /// Gets whether the data is loaded, but there is nothing to display.
        /// </summary>
        [ObservableProperty]
        public partial bool IsEmpty { get; private set; }

        //   ---   Public Methods   ---

        /// <summary>
        /// Displays more details of a node. Opening the displayed part again goes back to the one above.
        /// </summary>
        public void Open(BudgetNode node)
        {
            if (node.Key.Type is BudgetNodeType.Other or BudgetNodeType.OtherCategories)
                ShowAll();
            else if (node.Key.Type == BudgetNodeType.Income)
                Focus(null);
            else if (node.Key == _focus)
                Focus(BudgetNavigation.GetParent(node.Key));
            else if (BudgetNavigation.CanFocus(node.Key.Type))
                Focus(node.Key);
        }

        /// <summary>
        /// Displays a part in detail.
        /// </summary>
        /// <param name="focus">The part, or <see langword="null"/> for the overview.</param>
        public void Focus(BudgetNodeKey? focus)
        {
            if (focus == _focus && !_isShowingAll)
                return;

            _focus = focus;
            _isShowingAll = false;
            UpdateGraph();
        }

        //   ---   Protected Methods   ---

        protected override void Clear()
        {
            IsBreakdownVisible = false;
            IsEmpty = false;
        }

        protected override async Task<Action> LoadAsync()
        {
            BudgetDetails details = await BudgetStore.LoadDetailsAsync(DateOnly.FromDateTime(DateTime.Today));
            return () => Display(details);
        }

        //   ---   Private Methods   ---

        private void Display(BudgetDetails details)
        {
            Budget budget = details.Budget;
            decimal monthlyLeftover = AmountFormatter.Round(budget.Leftover / TimeUnitExtensions.MONTHS_PER_YEAR);

            _details = details;
            UpdateGraph();

            MonthlyLeftover = AmountFormatter.Format(monthlyLeftover);
            YearlyLeftover = AmountFormatter.Format(budget.Leftover);
            IsLeftoverNegative = monthlyLeftover < 0;

            IsEmpty = Graph.Nodes.Count == 0;
            IsBreakdownVisible = !IsEmpty;
        }

        private void ShowAll()
        {
            _isShowingAll = true;
            UpdateGraph();
        }

        private void UpdateGraph()
        {
            BudgetGraph graph = BudgetGraphBuilder.Create(_details, _focus, _isShowingAll);

            // The focused part could have been deleted on another page.
            if (_focus is not null && !graph.Nodes.Any(node => node.Key == _focus))
            {
                _focus = null;
                graph = BudgetGraphBuilder.Create(_details);
            }

            Path = BudgetNavigation.GetPath(_focus)
                .Select(key => new DashboardPathItem(GetName(graph, key), key))
                .Prepend(new DashboardPathItem(ResourceManager.GetString("DashboardPage/Overview"), null))
                .ToList();
            Graph = graph;
        }

        /// <remarks>
        /// Parts above the displayed ones are not in the graph, but these don't have their own name.
        /// </remarks>
        private static string GetName(BudgetGraph graph, BudgetNodeKey key)
            => graph.Nodes.FirstOrDefault(node => node.Key == key) is BudgetNode node
                ? BudgetNodeFormatter.GetName(node)
                : BudgetNodeFormatter.GetName(key.Type);
    }
}
