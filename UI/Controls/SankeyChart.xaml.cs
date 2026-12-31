using System.Diagnostics;
using global::Windows.UI.ViewManagement;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using PersFinanceManager.Models.Dashboard;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Sankey diagram of a <see cref="BudgetGraph"/>. The height of the bars and flows shows the amount.
    /// If the graph changes, the nodes move to their new position.
    /// </summary>
    public sealed partial class SankeyChart : UserControl
    {
        private const double MIN_HEIGHT = 400;
        private const double MIN_COLUMN_WIDTH = 136;

        private static readonly TimeSpan _transitionDuration = TimeSpan.FromMilliseconds(450);

        public static readonly DependencyProperty GraphProperty = DependencyProperty.Register(
            nameof(Graph), typeof(BudgetGraph), typeof(SankeyChart),
            new PropertyMetadata(BudgetGraph.Empty, (sender, _) => ((SankeyChart)sender).Update(animate: true)));

        private readonly UISettings _uiSettings = new();
        private readonly Stopwatch _transitionTime = new();
        private readonly Dictionary<BudgetNodeKey, SankeyNodeView> _nodes = [];
        private readonly Dictionary<BudgetFlow, SankeyFlowView> _flows = [];

        /// <summary>
        /// The currently displayed layout, or <see langword="null"/> if there is none.
        /// </summary>
        private SankeyLayout? _layout;

        /// <summary>
        /// The running transition, or <see langword="null"/> if there is none.
        /// </summary>
        private SankeyTransition? _transition;

        public SankeyChart()
        {
            InitializeComponent();

            ActualThemeChanged += (_, _) => Update(animate: false);
            Unloaded += (_, _) => EndTransition();
        }

        /// <summary>
        /// Raised when the user clicks a node or activates it with the keyboard.
        /// </summary>
        public event EventHandler<BudgetNode>? NodeClicked;

        public BudgetGraph Graph
        {
            get => (BudgetGraph)GetValue(GraphProperty);
            set => SetValue(GraphProperty, value);
        }

        private void Scroller_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (e.NewSize.Width != e.PreviousSize.Width)
                Update(animate: false);
        }

        private void Update(bool animate)
        {
            EndTransition();

            if (Scroller.ActualWidth <= 0)
                return;

            int columnCount = Graph.Nodes.Select(node => node.Column).Distinct().Count();
            double width = Math.Max(Scroller.ActualWidth, columnCount * MIN_COLUMN_WIDTH);
            SankeyLayout layout = SankeyLayout.Create(Graph, width, MIN_HEIGHT);

            ChartGrid.Width = width;
            UpdateNodes();
            UpdateFlows();

            if (animate && _layout is { Nodes.Count: > 0 } && layout.Nodes.Count > 0 && _uiSettings.AnimationsEnabled)
            {
                StartTransition(new SankeyTransition(_layout, layout));
            }
            else
            {
                Arrange(layout);
            }
        }

        /// <summary>
        /// Creates the missing nodes. Existing ones are used again, so they can move and keep the keyboard focus.
        /// </summary>
        private void UpdateNodes()
        {
            HashSet<BudgetNodeKey> keys = [.. Graph.Nodes.Select(node => node.Key)];

            foreach (BudgetNodeKey key in _nodes.Keys.Where(key => !keys.Contains(key)).ToList())
            {
                NodesCanvas.Children.Remove(_nodes[key]);
                _nodes.Remove(key);
            }

            for (int i = 0; i < Graph.Nodes.Count; i++)
            {
                BudgetNode node = Graph.Nodes[i];

                if (!_nodes.TryGetValue(node.Key, out SankeyNodeView? view))
                {
                    view = new SankeyNodeView();
                    view.Clicked += (_, clickedNode) => NodeClicked?.Invoke(this, clickedNode);

                    _nodes.Add(node.Key, view);
                    NodesCanvas.Children.Add(view);
                }

                view.SetNode(node, Graph, i);
            }
        }

        private void UpdateFlows()
        {
            Dictionary<BudgetNodeKey, BudgetNode> nodes = Graph.Nodes.ToDictionary(node => node.Key);

            FlowsCanvas.Children.Clear();
            _flows.Clear();

            foreach (BudgetFlow flow in Graph.Flows)
            {
                SankeyFlowView view = new(nodes[flow.Source], nodes[flow.Target], ActualTheme);

                _flows.Add(flow, view);
                FlowsCanvas.Children.Add(view.Element);
            }
        }

        private void Arrange(SankeyLayout layout)
        {
            _layout = layout;
            ChartGrid.Height = layout.Height;

            foreach (SankeyNodeLayout node in layout.Nodes)
                _nodes[node.Node.Key].Arrange(node, layout.ColumnWidth);

            foreach (SankeyFlowLayout flow in layout.Flows)
                _flows[flow.Flow].Arrange(flow);
        }

        private void StartTransition(SankeyTransition transition)
        {
            _transition = transition;
            _transitionTime.Restart();
            Arrange(transition.GetLayout(0));

            CompositionTarget.Rendering += CompositionTarget_Rendering;
        }

        private void CompositionTarget_Rendering(object? sender, object e)
        {
            double progress = Math.Min(1, _transitionTime.Elapsed / _transitionDuration);

            // Starts fast and slows down at the end.
            Arrange(_transition!.GetLayout(1 - Math.Pow(1 - progress, 3)));

            if (progress >= 1)
                EndTransition();
        }

        /// <remarks>
        /// The event is static, so it would keep the chart alive.
        /// </remarks>
        private void EndTransition()
        {
            if (_transition is null)
                return;

            CompositionTarget.Rendering -= CompositionTarget_Rendering;
            _transition = null;
        }
    }
}
