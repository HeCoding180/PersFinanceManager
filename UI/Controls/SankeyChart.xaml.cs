using global::Windows.Foundation;
using global::Windows.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Peers;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using PersFinanceManager.Models.Dashboard;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Sankey diagram of a <see cref="BudgetGraph"/>. The height of the bars and flows shows the amount.
    /// Hovering over a bar or its label shows the details.
    /// </summary>
    public sealed partial class SankeyChart : UserControl
    {
        private const double MIN_HEIGHT = 400;
        private const double MIN_COLUMN_WIDTH = 136;
        private const double BAR_CORNER_RADIUS = 4;
        private const double LABEL_SPACING = 8;
        private const double FLOW_OPACITY = 0.3;

        public static readonly DependencyProperty GraphProperty = DependencyProperty.Register(
            nameof(Graph), typeof(BudgetGraph), typeof(SankeyChart),
            new PropertyMetadata(BudgetGraph.Empty, (sender, _) => ((SankeyChart)sender).Update()));

        public SankeyChart()
        {
            InitializeComponent();
            ActualThemeChanged += (_, _) => Update();
        }

        public BudgetGraph Graph
        {
            get => (BudgetGraph)GetValue(GraphProperty);
            set => SetValue(GraphProperty, value);
        }

        private void Scroller_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (e.NewSize.Width != e.PreviousSize.Width)
                Update();
        }

        private void Update()
        {
            ChartCanvas.Children.Clear();

            if (Scroller.ActualWidth <= 0 || Graph.Nodes.Count == 0)
                return;

            int columnCount = Graph.Nodes.Select(node => node.Column).Distinct().Count();
            double width = Math.Max(Scroller.ActualWidth, columnCount * MIN_COLUMN_WIDTH);
            SankeyLayout layout = SankeyLayout.Create(Graph, width, MIN_HEIGHT);

            ChartCanvas.Width = width;
            ChartCanvas.Height = layout.Height;

            Dictionary<BudgetNodeKey, BudgetNode> nodes = Graph.Nodes.ToDictionary(node => node.Key);

            // The labels are on top of the flows.
            foreach (SankeyFlowLayout flow in layout.Flows)
                ChartCanvas.Children.Add(CreateFlow(flow, nodes[flow.Flow.Source], nodes[flow.Flow.Target]));

            foreach (SankeyNodeLayout node in layout.Nodes)
                AddNode(node, layout.ColumnWidth);
        }

        /// <summary>
        /// Creates a curved band that changes from the color of its source to the one of its target.
        /// </summary>
        private Path CreateFlow(SankeyFlowLayout flow, BudgetNode source, BudgetNode target)
        {
            double middleX = (flow.StartX + flow.EndX) / 2;
            double startBottom = flow.StartY + flow.Thickness;
            double endBottom = flow.EndY + flow.Thickness;

            PathFigure figure = new() { StartPoint = new Point(flow.StartX, flow.StartY), IsClosed = true };

            figure.Segments.Add(new BezierSegment
            {
                Point1 = new Point(middleX, flow.StartY),
                Point2 = new Point(middleX, flow.EndY),
                Point3 = new Point(flow.EndX, flow.EndY)
            });
            figure.Segments.Add(new LineSegment { Point = new Point(flow.EndX, endBottom) });
            figure.Segments.Add(new BezierSegment
            {
                Point1 = new Point(middleX, endBottom),
                Point2 = new Point(middleX, startBottom),
                Point3 = new Point(flow.StartX, startBottom)
            });

            PathGeometry geometry = new();
            geometry.Figures.Add(figure);

            LinearGradientBrush brush = new() { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
            brush.GradientStops.Add(new GradientStop { Color = GetColor(source), Offset = 0 });
            brush.GradientStops.Add(new GradientStop { Color = GetColor(target), Offset = 1 });

            return new Path { Data = geometry, Fill = brush, Opacity = FLOW_OPACITY };
        }

        private void AddNode(SankeyNodeLayout layout, double columnWidth)
        {
            double height = Math.Max(layout.Height, SankeyLayout.LABEL_HEIGHT);

            Grid container = new()
            {
                // Without a background, only the bar and the text would react to the pointer.
                Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
                Height = height,
                MaxWidth = columnWidth - LABEL_SPACING,
                ColumnSpacing = LABEL_SPACING
            };

            container.ColumnDefinitions.Add(new ColumnDefinition { Width = GridLength.Auto });
            container.ColumnDefinitions.Add(new ColumnDefinition());

            container.Children.Add(new Border
            {
                Background = new SolidColorBrush(GetColor(layout.Node)),
                CornerRadius = new CornerRadius(Math.Min(BAR_CORNER_RADIUS, layout.Height / 2)),
                Width = SankeyLayout.BAR_WIDTH,
                Height = layout.Height,
                VerticalAlignment = VerticalAlignment.Center
            });

            StackPanel label = CreateLabel(layout.Node);
            Grid.SetColumn(label, 1);
            container.Children.Add(label);

            ToolTipService.SetToolTip(container, new ToolTip { Content = CreateDetails(layout.Node) });
            AutomationProperties.SetName(container, $"{GetName(layout.Node)}, {AmountFormatter.Format(layout.Node.MonthlyAmount)}");
            AutomationProperties.SetAccessibilityView(container, AccessibilityView.Content);

            Canvas.SetLeft(container, layout.X);
            Canvas.SetTop(container, layout.CenterY - height / 2);
            ChartCanvas.Children.Add(container);
        }

        private static StackPanel CreateLabel(BudgetNode node)
        {
            StackPanel label = new() { VerticalAlignment = VerticalAlignment.Center };

            label.Children.Add(new TextBlock
            {
                Text = GetName(node),
                Style = GetStyle("BodyStrongTextBlockStyle"),
                TextTrimming = TextTrimming.CharacterEllipsis,
                TextWrapping = TextWrapping.NoWrap
            });

            TextBlock amount = new()
            {
                Text = AmountFormatter.Format(node.MonthlyAmount),
                Style = GetStyle("CaptionTextBlockStyle"),
                TextTrimming = TextTrimming.CharacterEllipsis,
                TextWrapping = TextWrapping.NoWrap
            };

            if (node.Key.Type == BudgetNodeType.Shortfall)
                amount.Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"];

            label.Children.Add(amount);
            return label;
        }

        private StackPanel CreateDetails(BudgetNode node)
        {
            StackPanel details = new() { Spacing = 2 };

            details.Children.Add(new TextBlock { Text = GetName(node), Style = GetStyle("BodyStrongTextBlockStyle") });

            // The share of the total income itself is always 100 %.
            if (node.Key.Type != BudgetNodeType.Income && Graph.GetIncomeShare(node) is double share)
            {
                details.Children.Add(new TextBlock
                {
                    Text = string.Format(ResourceManager.GetString("SankeyChart/ShareText"), share.ToString("P1"))
                });
            }

            details.Children.Add(new TextBlock { Text = FormatAmount("MonthlyAmount", node.MonthlyAmount) });
            details.Children.Add(new TextBlock { Text = FormatAmount("YearlyAmount", node.YearlyAmount) });

            return details;
        }

        private Color GetColor(BudgetNode node) => ItemColors.CreateBrush(node.ColorIndex, ActualTheme).Color;

        private static string GetName(BudgetNode node)
            => node.Name ?? ResourceManager.GetString($"SankeyChart/{node.Key.Type}");

        private static string FormatAmount(string name, decimal amount)
            => string.Format(ResourceManager.GetGenericString(name), AmountFormatter.Format(amount));

        private static Style GetStyle(string name) => (Style)Application.Current.Resources[name];
    }
}
