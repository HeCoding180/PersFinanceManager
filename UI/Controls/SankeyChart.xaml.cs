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
        private const double MIN_COLUMN_WIDTH = 148;

        private static readonly TimeSpan _transitionDuration = TimeSpan.FromMilliseconds(450);

        public static readonly DependencyProperty GraphProperty = DependencyProperty.Register(
            nameof(Graph), typeof(BudgetGraph), typeof(SankeyChart),
            new PropertyMetadata(BudgetGraph.Empty, (sender, _) => ((SankeyChart)sender).Update(animate: true)));

        public static readonly DependencyProperty HighlightedKeyProperty = DependencyProperty.Register(
            nameof(HighlightedKey), typeof(BudgetNodeKey?), typeof(SankeyChart),
            new PropertyMetadata(null, (sender, _) => ((SankeyChart)sender).UpdateHighlight()));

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

        /// <summary>
        /// The node or flow below the pointer, or <see langword="null"/> if there is none.
        /// </summary>
        private object? _hovered;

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

        /// <summary>
        /// Gets or sets the key of the node that is highlighted while the pointer is somewhere else,
        /// or <see langword="null"/> if there is none.
        /// </summary>
        public BudgetNodeKey? HighlightedKey
        {
            get => (BudgetNodeKey?)GetValue(HighlightedKeyProperty);
            set => SetValue(HighlightedKeyProperty, value);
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
            _hovered = null;
            UpdateNodes();
            UpdateFlows();
            UpdateHighlight();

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
                    view.HoverStarted += (_, hoveredNode) => StartHover(hoveredNode.Key);
                    view.HoverEnded += (_, hoveredNode) => EndHover(hoveredNode.Key);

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
                SankeyFlowView view = new(flow, nodes[flow.Source], nodes[flow.Target], ActualTheme);
                view.Element.PointerEntered += (_, _) => StartHover(flow);
                view.Element.PointerExited += (_, _) => EndHover(flow);

                _flows.Add(flow, view);
                FlowsCanvas.Children.Add(view.Element);
            }
        }

        private void StartHover(object item)
        {
            _hovered = item;
            UpdateHighlight();
        }

        private void EndHover(object item)
        {
            // The pointer could have entered the next one already.
            if (!item.Equals(_hovered))
                return;

            _hovered = null;
            UpdateHighlight();
        }

        /// <summary>
        /// Emphasizes the hovered flow, or everything that is connected to the hovered or highlighted node.
        /// </summary>
        private void UpdateHighlight()
        {
            BudgetNodeKey? key = _hovered as BudgetNodeKey? ?? (_hovered is null ? HighlightedKey : null);

            // The key can belong to the next graph.
            if (key is not null && !_nodes.ContainsKey(key.Value))
                key = null;

            IReadOnlySet<BudgetFlow>? flows = _hovered is BudgetFlow hoveredFlow
                ? new HashSet<BudgetFlow> { hoveredFlow }
                : key is null ? null : Graph.GetConnectedFlows(key.Value);

            HashSet<BudgetNodeKey> connectedNodes = [.. flows?.SelectMany(flow => new[] { flow.Source, flow.Target }) ?? []];

            foreach ((BudgetFlow flow, SankeyFlowView view) in _flows)
                view.SetHighlighted(flows?.Contains(flow));

            foreach ((BudgetNodeKey nodeKey, SankeyNodeView view) in _nodes)
                view.SetDimmed(flows is not null && nodeKey != key && !connectedNodes.Contains(nodeKey));
        }

        private void Arrange(SankeyLayout layout)
        {
            _layout = layout;
            ChartGrid.Height = layout.Height;

            foreach (SankeyNodeLayout node in layout.Nodes)
                _nodes[node.Node.Key].Arrange(node);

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
