using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using PersFinanceManager.Models;
using PersFinanceManager.Models.Dashboard;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Column chart of the variable expenses per month with a line at the average. Months that don't count for the
    /// average are lighter. Hovering over a month shows its amount.
    /// </summary>
    public sealed partial class MonthlyAmountChart : UserControl
    {
        private const double MAX_BAR_WIDTH = 40;
        private const double BAR_SHARE = 0.6;
        private const double BAR_CORNER_RADIUS = 4;
        private const double OUTSIDE_AVERAGE_OPACITY = 0.4;
        private const double LINE_THICKNESS = 1;

        /// <summary>
        /// The amounts are only displayed below the months if there is enough space for them.
        /// </summary>
        private const double MIN_AMOUNT_WIDTH = 52;

        public static readonly DependencyProperty MonthsProperty = DependencyProperty.Register(
            nameof(Months), typeof(IReadOnlyList<MonthlyAmount>), typeof(MonthlyAmountChart),
            new PropertyMetadata(null, (sender, _) => ((MonthlyAmountChart)sender).Update()));

        public static readonly DependencyProperty AverageProperty = DependencyProperty.Register(
            nameof(Average), typeof(decimal), typeof(MonthlyAmountChart),
            new PropertyMetadata(0m, (sender, _) => ((MonthlyAmountChart)sender).Update()));

        public static readonly DependencyProperty ColorIndexProperty = DependencyProperty.Register(
            nameof(ColorIndex), typeof(int), typeof(MonthlyAmountChart),
            new PropertyMetadata(0, (sender, _) => ((MonthlyAmountChart)sender).Update()));

        public MonthlyAmountChart()
        {
            InitializeComponent();
            ActualThemeChanged += (_, _) => Update();
        }

        /// <summary>
        /// Gets or sets the months in chronological order.
        /// </summary>
        public IReadOnlyList<MonthlyAmount>? Months
        {
            get => (IReadOnlyList<MonthlyAmount>?)GetValue(MonthsProperty);
            set => SetValue(MonthsProperty, value);
        }

        /// <summary>
        /// Gets or sets the average amount per month.
        /// </summary>
        public decimal Average
        {
            get => (decimal)GetValue(AverageProperty);
            set => SetValue(AverageProperty, value);
        }

        /// <summary>
        /// Gets or sets the index of the <see cref="ItemColor"/> of the columns.
        /// </summary>
        public int ColorIndex
        {
            get => (int)GetValue(ColorIndexProperty);
            set => SetValue(ColorIndexProperty, value);
        }

        private void PlotCanvas_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            if (e.NewSize.Width != e.PreviousSize.Width)
                Update();
        }

        private void Update()
        {
            PlotCanvas.Children.Clear();
            LabelsGrid.Children.Clear();
            LabelsGrid.ColumnDefinitions.Clear();

            IReadOnlyList<MonthlyAmount> months = Months ?? [];

            if (months.Count == 0 || PlotCanvas.ActualWidth <= 0)
                return;

            AverageText.Text = string.Format(
                ResourceManager.GetString("MonthlyAmountChart/Average"), AmountFormatter.Format(Average));

            double columnWidth = PlotCanvas.ActualWidth / months.Count;
            decimal maximum = Math.Max(1m, Math.Max(Average, months.Max(month => month.Amount)));

            for (int i = 0; i < months.Count; i++)
            {
                AddColumn(months[i], i * columnWidth, columnWidth, (double)(months[i].Amount / maximum) * PlotCanvas.Height);
                AddLabel(months[i], columnWidth);
            }

            AddAverageLine(PlotCanvas.Height * (1 - (double)(Average / maximum)));
        }

        private void AddColumn(MonthlyAmount month, double x, double width, double height)
        {
            double radius = Math.Min(BAR_CORNER_RADIUS, height);

            Grid column = new()
            {
                // Without a background, only the bar itself would react to the pointer.
                Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
                Width = width,
                Height = PlotCanvas.Height
            };

            column.Children.Add(new Border
            {
                Background = ItemColors.CreateBrush(ColorIndex, ActualTheme),
                CornerRadius = new CornerRadius(radius, radius, 0, 0),
                Width = Math.Min(MAX_BAR_WIDTH, width * BAR_SHARE),
                Height = height,
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Bottom,
                Opacity = month.IsInAverage ? 1 : OUTSIDE_AVERAGE_OPACITY
            });

            ToolTipService.SetToolTip(
                column, $"{ExpenseDateFormatter.FormatMonth(month.Month)}: {AmountFormatter.Format(month.Amount)}");

            Canvas.SetLeft(column, x);
            PlotCanvas.Children.Add(column);
        }

        private void AddLabel(MonthlyAmount month, double width)
        {
            StackPanel label = new();
            label.Children.Add(CreateLabel(month.Month.ToString("MMM"), "TextFillColorPrimaryBrush"));

            if (width >= MIN_AMOUNT_WIDTH)
                label.Children.Add(CreateLabel(AmountFormatter.FormatWhole(month.Amount), "TextFillColorSecondaryBrush"));

            Grid.SetColumn(label, LabelsGrid.ColumnDefinitions.Count);
            LabelsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
            LabelsGrid.Children.Add(label);
        }

        private void AddAverageLine(double y)
            => PlotCanvas.Children.Add(new Line
            {
                X2 = PlotCanvas.ActualWidth,
                Y1 = y,
                Y2 = y,
                Stroke = (Brush)Application.Current.Resources["TextFillColorSecondaryBrush"],
                StrokeThickness = LINE_THICKNESS,
                StrokeDashArray = [4, 4],
                IsHitTestVisible = false
            });

        private static TextBlock CreateLabel(string text, string brush)
            => new()
            {
                Text = text,
                Style = (Style)Application.Current.Resources["CaptionTextBlockStyle"],
                Foreground = (Brush)Application.Current.Resources[brush],
                HorizontalAlignment = HorizontalAlignment.Center,
                TextWrapping = TextWrapping.NoWrap
            };
    }
}
