using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using PersFinanceManager.Models;
using PersFinanceManager.Models.Dashboard;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Bar and label of a <see cref="BudgetNode"/> in the <see cref="SankeyChart"/>. Hovering over it shows the details.
    /// </summary>
    public sealed partial class SankeyNodeView : UserControl
    {
        private const double BAR_CORNER_RADIUS = 4;

        /// <summary>
        /// Space between the label and the bars of the next column.
        /// </summary>
        private const double LABEL_SPACING = 8;

        private BudgetNode? _node;

        public SankeyNodeView()
        {
            InitializeComponent();

            Bar.Width = SankeyLayout.BAR_WIDTH;
            ActualThemeChanged += (_, _) => UpdateColors();
        }

        /// <summary>
        /// Raised when the user clicks the node or activates it with the keyboard.
        /// </summary>
        public event EventHandler<BudgetNode>? Clicked;

        /// <summary>
        /// Displays a node.
        /// </summary>
        /// <param name="node">The node.</param>
        /// <param name="graph">The graph that contains the node.</param>
        /// <param name="tabIndex">Position in the order in which the nodes are focused using the keyboard.</param>
        public void SetNode(BudgetNode node, BudgetGraph graph, int tabIndex)
        {
            _node = node;

            string name = BudgetNodeFormatter.GetName(node);
            string amount = AmountFormatter.Format(node.MonthlyAmount);

            NameText.Text = name;
            AmountText.Text = amount;
            NodeIcon.Icon = node.Icon;
            NodeIcon.ColorIndex = node.ColorIndex;
            NodeIcon.Visibility = node.Icon == ItemIcon.None ? Visibility.Collapsed : Visibility.Visible;
            ExpandIcon.Visibility = node.IsExpandable ? Visibility.Visible : Visibility.Collapsed;

            NodeButton.TabIndex = tabIndex;
            AutomationProperties.SetName(NodeButton, $"{name}, {amount}");
            ToolTipService.SetToolTip(NodeButton, new ToolTip { Content = CreateDetails(node, name, graph) });
            UpdateColors();
        }

        /// <summary>
        /// Moves the node.
        /// </summary>
        /// <param name="layout">The new position.</param>
        /// <param name="columnWidth">Space until the bars of the next column.</param>
        public void Arrange(SankeyNodeLayout layout, double columnWidth)
        {
            double height = Math.Max(layout.Height, SankeyLayout.LABEL_HEIGHT);

            NodeButton.Height = height;
            NodeButton.MaxWidth = columnWidth - LABEL_SPACING;
            Bar.Height = layout.Height;
            Bar.CornerRadius = new CornerRadius(Math.Min(BAR_CORNER_RADIUS, layout.Height / 2));
            Opacity = layout.Opacity;

            Canvas.SetLeft(this, layout.X);
            Canvas.SetTop(this, layout.CenterY - height / 2);
        }

        private void NodeButton_Click(object sender, RoutedEventArgs e)
        {
            if (_node is not null)
                Clicked?.Invoke(this, _node);
        }

        private void UpdateColors()
        {
            if (_node is null)
                return;

            Bar.Background = ItemColors.CreateBrush(_node.ColorIndex, ActualTheme);

            if (_node.Key.Type == BudgetNodeType.Shortfall)
                AmountText.Foreground = (Brush)Application.Current.Resources["SystemFillColorCriticalBrush"];
        }

        private static StackPanel CreateDetails(BudgetNode node, string name, BudgetGraph graph)
        {
            StackPanel details = new() { Spacing = 2 };

            details.Children.Add(new TextBlock
            {
                Text = name,
                Style = (Style)Application.Current.Resources["BodyStrongTextBlockStyle"]
            });

            // The share of the total income itself is always 100 %.
            if (node.Key.Type != BudgetNodeType.Income && graph.GetIncomeShare(node) is double share)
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

        private static string FormatAmount(string name, decimal amount)
            => string.Format(ResourceManager.GetGenericString(name), AmountFormatter.Format(amount));
    }
}
