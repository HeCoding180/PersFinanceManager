using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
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

        private const double DIMMED_OPACITY = 0.4;

        private static readonly TimeSpan _fadeDuration = TimeSpan.FromMilliseconds(150);

        private BudgetNode? _node;
        private double _layoutOpacity = 1;
        private bool _isDimmed;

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
        /// Raised when the pointer enters the node or it gets the keyboard focus.
        /// </summary>
        public event EventHandler<BudgetNode>? HoverStarted;

        /// <summary>
        /// Raised when the pointer leaves the node or it loses the keyboard focus.
        /// </summary>
        public event EventHandler<BudgetNode>? HoverEnded;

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
        public void Arrange(SankeyNodeLayout layout)
        {
            double height = Math.Max(layout.Height, SankeyLayout.LABEL_HEIGHT);

            NodeButton.Height = height;
            NodeButton.MaxWidth = layout.Width;
            Bar.Height = layout.Height;
            Bar.CornerRadius = new CornerRadius(Math.Min(BAR_CORNER_RADIUS, layout.Height / 2));

            // The transition of the chart changes the opacity itself.
            OpacityTransition = null;
            _layoutOpacity = layout.Opacity;
            UpdateOpacity();

            Canvas.SetLeft(this, layout.X);
            Canvas.SetTop(this, layout.CenterY - height / 2);
        }

        /// <summary>
        /// Changes whether the node is less visible, because others are highlighted.
        /// </summary>
        public void SetDimmed(bool isDimmed)
        {
            if (isDimmed == _isDimmed)
                return;

            _isDimmed = isDimmed;
            OpacityTransition = new ScalarTransition { Duration = _fadeDuration };
            UpdateOpacity();
        }

        private void UpdateOpacity() => Opacity = _layoutOpacity * (_isDimmed ? DIMMED_OPACITY : 1);

        private void NodeButton_PointerEntered(object sender, PointerRoutedEventArgs e) => StartHover();

        private void NodeButton_PointerExited(object sender, PointerRoutedEventArgs e) => EndHover();

        private void NodeButton_GotFocus(object sender, RoutedEventArgs e)
        {
            // Clicking the node also moves the focus, which would keep it highlighted afterwards.
            if (NodeButton.FocusState == FocusState.Keyboard)
                StartHover();
        }

        private void NodeButton_LostFocus(object sender, RoutedEventArgs e) => EndHover();

        private void StartHover()
        {
            if (_node is not null)
                HoverStarted?.Invoke(this, _node);
        }

        private void EndHover()
        {
            if (_node is not null)
                HoverEnded?.Invoke(this, _node);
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
