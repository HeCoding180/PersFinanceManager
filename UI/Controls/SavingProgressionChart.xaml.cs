using global::Windows.Foundation;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Line chart of the amount that is saved over time. Every point is labeled with its time and amount.
    /// </summary>
    public sealed partial class SavingProgressionChart : UserControl
    {
        private const double DOT_SIZE = 10;
        private const double LINE_THICKNESS = 2;
        private const double GUIDE_THICKNESS = 1;
        private const double GUIDE_OPACITY = 0.4;
        private const double AREA_OPACITY = 0.15;

        /// <summary>
        /// Size of the area around a dot that shows its tool tip.
        /// </summary>
        private const double HOVER_SIZE = 32;

        public static readonly DependencyProperty PointsProperty = DependencyProperty.Register(
            nameof(Points), typeof(IReadOnlyList<SavingProgress>), typeof(SavingProgressionChart),
            new PropertyMetadata(null, (sender, _) => ((SavingProgressionChart)sender).Update()));

        public static readonly DependencyProperty ColorIndexProperty = DependencyProperty.Register(
            nameof(ColorIndex), typeof(int), typeof(SavingProgressionChart),
            new PropertyMetadata(0, (sender, _) => ((SavingProgressionChart)sender).UpdatePlot()));

        public SavingProgressionChart()
        {
            InitializeComponent();
            ActualThemeChanged += (_, _) => UpdatePlot();
        }

        /// <summary>
        /// Gets or sets the points in chronological order. The time between them has to be equal.
        /// </summary>
        public IReadOnlyList<SavingProgress>? Points
        {
            get => (IReadOnlyList<SavingProgress>?)GetValue(PointsProperty);
            set => SetValue(PointsProperty, value);
        }

        /// <summary>
        /// Gets or sets the index of the <see cref="ItemColor"/> of the line.
        /// </summary>
        public int ColorIndex
        {
            get => (int)GetValue(ColorIndexProperty);
            set => SetValue(ColorIndexProperty, value);
        }

        private void PlotCanvas_SizeChanged(object sender, SizeChangedEventArgs e) => UpdatePlot();

        private void Update()
        {
            UpdateLabels();
            UpdatePlot();
        }

        /// <summary>
        /// Creates a column with the time and amount of each point.
        /// </summary>
        private void UpdateLabels()
        {
            LabelsGrid.Children.Clear();
            LabelsGrid.ColumnDefinitions.Clear();

            foreach (SavingProgress point in Points ?? [])
            {
                StackPanel label = new();
                label.Children.Add(CreateLabel(GetTimeText(point), "BodyStrongTextBlockStyle"));
                label.Children.Add(CreateLabel(AmountFormatter.FormatWhole(point.Amount), "CaptionTextBlockStyle"));

                Grid.SetColumn(label, LabelsGrid.ColumnDefinitions.Count);
                LabelsGrid.ColumnDefinitions.Add(new ColumnDefinition { Width = new GridLength(1, GridUnitType.Star) });
                LabelsGrid.Children.Add(label);
            }
        }

        /// <summary>
        /// Draws the line. Every point is centered above its label.
        /// </summary>
        private void UpdatePlot()
        {
            PlotCanvas.Children.Clear();

            IReadOnlyList<SavingProgress> points = Points ?? [];

            if (points.Count == 0 || PlotCanvas.ActualWidth <= 0)
                return;

            double columnWidth = PlotCanvas.ActualWidth / points.Count;
            double bottom = PlotCanvas.Height - DOT_SIZE / 2;
            double plotHeight = PlotCanvas.Height - DOT_SIZE;
            decimal maximum = Math.Max(1m, points.Max(point => point.Amount));

            List<Point> positions = points
                .Select((point, index) => new Point(
                    (index + 0.5) * columnWidth, bottom - plotHeight * (double)(point.Amount / maximum)))
                .ToList();

            Brush brush = ItemColors.CreateBrush(ColorIndex, ActualTheme);

            Polygon area = new() { Fill = brush, Opacity = AREA_OPACITY };
            area.Points.Add(new Point(positions[0].X, bottom));
            positions.ForEach(area.Points.Add);
            area.Points.Add(new Point(positions[^1].X, bottom));
            PlotCanvas.Children.Add(area);

            foreach (Point position in positions)
            {
                PlotCanvas.Children.Add(new Line
                {
                    X1 = position.X,
                    Y1 = position.Y,
                    X2 = position.X,
                    Y2 = bottom,
                    Stroke = brush,
                    StrokeThickness = GUIDE_THICKNESS,
                    Opacity = GUIDE_OPACITY
                });
            }

            Polyline line = new() { Stroke = brush, StrokeThickness = LINE_THICKNESS };
            positions.ForEach(line.Points.Add);
            PlotCanvas.Children.Add(line);

            for (int i = 0; i < points.Count; i++)
                PlotCanvas.Children.Add(CreateDot(points[i], positions[i], brush));
        }

        private static Grid CreateDot(SavingProgress point, Point position, Brush brush)
        {
            Grid dot = new()
            {
                // Without a background, only the dot itself would react to the pointer.
                Background = new SolidColorBrush(Microsoft.UI.Colors.Transparent),
                Width = HOVER_SIZE,
                Height = HOVER_SIZE
            };

            dot.Children.Add(new Ellipse { Width = DOT_SIZE, Height = DOT_SIZE, Fill = brush });
            Canvas.SetLeft(dot, position.X - HOVER_SIZE / 2);
            Canvas.SetTop(dot, position.Y - HOVER_SIZE / 2);
            ToolTipService.SetToolTip(dot, $"{GetTimeText(point)}: {AmountFormatter.Format(point.Amount)}");

            return dot;
        }

        private static TextBlock CreateLabel(string text, string style)
            => new()
            {
                Text = text,
                Style = (Style)Application.Current.Resources[style],
                HorizontalAlignment = HorizontalAlignment.Center,
                TextTrimming = TextTrimming.CharacterEllipsis,
                TextWrapping = TextWrapping.NoWrap
            };

        private static string GetTimeText(SavingProgress point)
            => point.Years == 0
                ? ResourceManager.GetString("SavingProgressionChart/Today")
                : DateSpanFormatter.FormatYears(point.Years);
    }
}
