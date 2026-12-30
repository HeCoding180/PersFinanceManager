using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Database;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the dashboard page.
    /// </summary>
    public sealed partial class DashboardViewModel : DatabaseViewModel
    {
        //   ---   Properties   ---

        /// <summary>
        /// Gets the income and everything it is used for in display order.
        /// </summary>
        [ObservableProperty]
        public partial IReadOnlyList<BudgetStep> Steps { get; private set; } = [];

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

        //   ---   Protected Methods   ---

        protected override void Clear()
        {
            IsBreakdownVisible = false;
            IsEmpty = false;
        }

        protected override async Task<Action> LoadAsync()
        {
            Budget budget = await BudgetStore.LoadAsync(DateOnly.FromDateTime(DateTime.Today));
            return () => Display(budget);
        }

        //   ---   Private Methods   ---

        private void Display(Budget budget)
        {
            decimal monthlyLeftover = AmountFormatter.Round(budget.Leftover / TimeUnitExtensions.MONTHS_PER_YEAR);

            Steps = BudgetBreakdown.Create(budget);
            MonthlyLeftover = AmountFormatter.Format(monthlyLeftover);
            YearlyLeftover = AmountFormatter.Format(budget.Leftover);
            IsLeftoverNegative = monthlyLeftover < 0;

            IsEmpty = Steps.All(step => step.YearlyAmount == 0);
            IsBreakdownVisible = !IsEmpty;
        }
    }
}
