using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Stair with the income at the top and a bar for everything it is used for below.
    /// Hovering over a row shows its details.
    /// </summary>
    public sealed partial class BudgetChart : UserControl
    {
        private const double BAR_HEIGHT = 44;
        private const double BAR_CORNER_RADIUS = 4;

        /// <summary>
        /// Keeps very small amounts visible.
        /// </summary>
        private const double BAR_MIN_WIDTH = 4;

        private const double INCOME_END_THICKNESS = 2;

        /// <summary>
        /// Space between the row and its details.
        /// </summary>
        private const double TOOL_TIP_SPACING = 8;

        private const int NAME_COLUMN = 0;
        private const int BAR_COLUMN = 1;
        private const int AMOUNT_COLUMN = 2;

        public static readonly DependencyProperty StepsProperty = DependencyProperty.Register(
            nameof(Steps), typeof(IReadOnlyList<BudgetStep>), typeof(BudgetChart),
            new PropertyMetadata(null, (sender, _) => ((BudgetChart)sender).Update()));

        public BudgetChart()
        {
            InitializeComponent();
            ActualThemeChanged += (_, _) => Update();
        }

        /// <summary>
        /// Gets or sets the steps, displayed from top to bottom.
        /// </summary>
        public IReadOnlyList<BudgetStep>? Steps
        {
            get => (IReadOnlyList<BudgetStep>?)GetValue(StepsProperty);
            set => SetValue(StepsProperty, value);
        }

        private void Update()
        {
            StepsGrid.Children.Clear();
            StepsGrid.RowDefinitions.Clear();

            IReadOnlyList<BudgetStep> steps = Steps ?? [];

            for (int row = 0; row < steps.Count; row++)
            {
                StepsGrid.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });

                AddToRow(CreateName(steps[row]), row, NAME_COLUMN);
                AddToRow(CreateBar(steps[row]), row, BAR_COLUMN);
                AddToRow(CreateAmount(steps[row]), row, AMOUNT_COLUMN);
            }

            AddIncomeEnd(steps);
        }

        private void AddToRow(FrameworkElement element, int row, int column)
        {
            Grid.SetRow(element, row);
            Grid.SetColumn(element, column);
            StepsGrid.Children.Add(element);
        }

        /// <summary>
        /// Marks the end of the income with a line across all rows if more money is used than received.
        /// </summary>
        private void AddIncomeEnd(IReadOnlyList<BudgetStep> steps)
        {
            BudgetStep? income = steps.FirstOrDefault(step => step.Type == BudgetStepType.Income);

            if (income is null || income.YearlyAmount <= 0 || !steps.Any(IsOverspent))
                return;

            Grid container = CreatePositionedGrid(income.End, income.End);
            container.IsHitTestVisible = false;

            Border line = new()
            {
                Background = GetBrush("TextFillColorSecondaryBrush"),
                Width = INCOME_END_THICKNESS,
                HorizontalAlignment = HorizontalAlignment.Left
            };

            Grid.SetColumn(line, 2);
            container.Children.Add(line);

            Grid.SetRowSpan(container, steps.Count);
            AddToRow(container, 0, BAR_COLUMN);
        }

        private Grid CreateBar(BudgetStep step)
        {
            Grid row = CreatePositionedGrid(step.Start, step.End);
            row.Height = BAR_HEIGHT;
            row.CornerRadius = new CornerRadius(BAR_CORNER_RADIUS);

            // The background shows the total width and lets the entire row react to the pointer.
            row.Background = GetBrush("SubtleFillColorSecondaryBrush");

            if (step.End > step.Start)
            {
                row.ColumnDefinitions[1].MinWidth = BAR_MIN_WIDTH;

                Border bar = new()
                {
                    Background = CreateBarBrush(step),
                    CornerRadius = new CornerRadius(BAR_CORNER_RADIUS)
                };

                Grid.SetColumn(bar, 1);
                row.Children.Add(bar);
            }

            ToolTipService.SetToolTip(row, new ToolTip
            {
                Content = CreateDetails(step),
                Placement = PlacementMode.Bottom,
                VerticalOffset = TOOL_TIP_SPACING
            });

            return row;
        }

        private Brush CreateBarBrush(BudgetStep step)
            => step.Type switch
            {
                BudgetStepType.Income => CreateItemBrush(ItemColor.Blue),
                BudgetStepType.Expenses => CreateItemBrush(ItemColor.Orange),
                BudgetStepType.Savings => CreateItemBrush(ItemColor.Aqua),
                BudgetStepType.Investments => CreateItemBrush(ItemColor.Yellow),
                BudgetStepType.Leftover => IsOverspent(step)
                    ? GetBrush("SystemFillColorCriticalBrush")
                    : ItemColors.CreateBrush(BreakdownItem.NO_COLOR_INDEX, ActualTheme),
                _ => throw new InvalidOperationException($"Unknown budget step: {step.Type}")
            };

        private SolidColorBrush CreateItemBrush(ItemColor color) => ItemColors.CreateBrush((int)color, ActualTheme);

        private static TextBlock CreateName(BudgetStep step)
            => new()
            {
                Text = GetName(step),
                Style = GetStyle("BodyStrongTextBlockStyle"),
                VerticalAlignment = VerticalAlignment.Center
            };

        private static StackPanel CreateAmount(BudgetStep step)
        {
            StackPanel panel = new() { VerticalAlignment = VerticalAlignment.Center };

            TextBlock amount = new()
            {
                Text = AmountFormatter.Format(step.MonthlyAmount),
                Style = GetStyle("BodyStrongTextBlockStyle"),
                HorizontalAlignment = HorizontalAlignment.Right
            };

            if (IsOverspent(step))
                amount.Foreground = GetBrush("SystemFillColorCriticalBrush");

            panel.Children.Add(amount);

            if (step.Share is double share)
            {
                panel.Children.Add(new TextBlock
                {
                    Text = share.ToString("P1"),
                    Style = GetStyle("CaptionTextBlockStyle"),
                    Foreground = GetBrush("TextFillColorSecondaryBrush"),
                    HorizontalAlignment = HorizontalAlignment.Right
                });
            }

            return panel;
        }

        private static StackPanel CreateDetails(BudgetStep step)
        {
            StackPanel details = new() { Spacing = 2 };

            details.Children.Add(new TextBlock { Text = GetName(step), Style = GetStyle("BodyStrongTextBlockStyle") });

            if (step.Share is double share)
            {
                details.Children.Add(new TextBlock
                {
                    Text = string.Format(ResourceManager.GetString("BudgetChart/ShareText"), share.ToString("P1"))
                });
            }

            details.Children.Add(new TextBlock { Text = FormatAmount("MonthlyAmount", step.MonthlyAmount) });
            details.Children.Add(new TextBlock { Text = FormatAmount("YearlyAmount", step.YearlyAmount) });

            return details;
        }

        /// <summary>
        /// Creates a grid with three columns. The one in the middle covers the area between the positions (0 to 1).
        /// </summary>
        private static Grid CreatePositionedGrid(double start, double end)
        {
            Grid grid = new();

            foreach (double width in new[] { start, end - start, 1 - end })
                grid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(Math.Max(0, width), GridUnitType.Star) });

            return grid;
        }

        private static bool IsOverspent(BudgetStep step)
            => step.Type == BudgetStepType.Leftover && AmountFormatter.Round(step.MonthlyAmount) < 0;

        private static string GetName(BudgetStep step) => ResourceManager.GetString($"BudgetChart/{step.Type}");

        private static string FormatAmount(string name, decimal amount)
            => string.Format(ResourceManager.GetGenericString(name), AmountFormatter.Format(amount));

        private static Brush GetBrush(string name) => (Brush)Application.Current.Resources[name];

        private static Style GetStyle(string name) => (Style)Application.Current.Resources[name];
    }
}
