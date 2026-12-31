using global::Windows.Foundation;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using PersFinanceManager.Models;
using PersFinanceManager.Models.Dashboard;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;
using Path = Microsoft.UI.Xaml.Shapes.Path;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Curved band between two nodes of the <see cref="SankeyChart"/>. It changes from the color of its source to the one
    /// of its target.
    /// </summary>
    internal sealed class SankeyFlowView
    {
        private const double FLOW_OPACITY = 0.3;
        private const double HIGHLIGHTED_OPACITY = 0.55;
        private const double DIMMED_OPACITY = 0.1;

        private static readonly TimeSpan _fadeDuration = TimeSpan.FromMilliseconds(150);

        private readonly PathFigure _figure = new() { IsClosed = true };
        private readonly BezierSegment _top = new();
        private readonly LineSegment _end = new();
        private readonly BezierSegment _bottom = new();
        private double _layoutOpacity = 1;
        private double _highlightOpacity = FLOW_OPACITY;

        /// <summary>
        /// Creates the band. It is not visible until <see cref="Arrange"/> is called.
        /// </summary>
        /// <param name="flow">The displayed flow.</param>
        /// <param name="source">The node the money comes from.</param>
        /// <param name="target">The node the money goes to.</param>
        /// <param name="theme">Theme of the chart.</param>
        public SankeyFlowView(BudgetFlow flow, BudgetNode source, BudgetNode target, ElementTheme theme)
        {
            _figure.Segments.Add(_top);
            _figure.Segments.Add(_end);
            _figure.Segments.Add(_bottom);

            PathGeometry geometry = new();
            geometry.Figures.Add(_figure);

            LinearGradientBrush brush = new() { StartPoint = new Point(0, 0), EndPoint = new Point(1, 0) };
            brush.GradientStops.Add(new GradientStop { Color = ItemColors.CreateBrush(source.ColorIndex, theme).Color, Offset = 0 });
            brush.GradientStops.Add(new GradientStop { Color = ItemColors.CreateBrush(target.ColorIndex, theme).Color, Offset = 1 });

            Element = new Path { Data = geometry, Fill = brush };
            ToolTipService.SetToolTip(Element, new ToolTip { Content = CreateDetails(flow, source, target) });
        }

        /// <summary>
        /// Gets the element to add to the chart.
        /// </summary>
        public Path Element { get; }

        /// <summary>
        /// Moves the band.
        /// </summary>
        public void Arrange(SankeyFlowLayout layout)
        {
            double middleX = (layout.StartX + layout.EndX) / 2;
            double startBottom = layout.StartY + layout.StartThickness;
            double endBottom = layout.EndY + layout.EndThickness;

            _figure.StartPoint = new Point(layout.StartX, layout.StartY);

            _top.Point1 = new Point(middleX, layout.StartY);
            _top.Point2 = new Point(middleX, layout.EndY);
            _top.Point3 = new Point(layout.EndX, layout.EndY);

            _end.Point = new Point(layout.EndX, endBottom);

            _bottom.Point1 = new Point(middleX, endBottom);
            _bottom.Point2 = new Point(middleX, startBottom);
            _bottom.Point3 = new Point(layout.StartX, startBottom);

            // The transition of the chart changes the opacity itself.
            Element.OpacityTransition = null;
            _layoutOpacity = layout.Opacity;
            UpdateOpacity();
        }

        /// <summary>
        /// Changes how visible the band is.
        /// </summary>
        /// <param name="isHighlighted">
        /// Whether the band is emphasized, or <see langword="null"/> if nothing is highlighted.
        /// </param>
        public void SetHighlighted(bool? isHighlighted)
        {
            _highlightOpacity = isHighlighted switch
            {
                true => HIGHLIGHTED_OPACITY,
                false => DIMMED_OPACITY,
                null => FLOW_OPACITY
            };

            Element.OpacityTransition = new ScalarTransition { Duration = _fadeDuration };
            UpdateOpacity();
        }

        private void UpdateOpacity() => Element.Opacity = _highlightOpacity * _layoutOpacity;

        private static StackPanel CreateDetails(BudgetFlow flow, BudgetNode source, BudgetNode target)
        {
            StackPanel details = new() { Spacing = 2 };

            details.Children.Add(new TextBlock
            {
                Text = string.Format(
                    ResourceManager.GetString("SankeyChart/FlowText"),
                    BudgetNodeFormatter.GetName(source),
                    BudgetNodeFormatter.GetName(target)),
                Style = (Style)Application.Current.Resources["BodyStrongTextBlockStyle"]
            });

            details.Children.Add(new TextBlock
            {
                Text = string.Format(
                    ResourceManager.GetGenericString("MonthlyAmount"),
                    AmountFormatter.Format(flow.YearlyAmount / TimeUnitExtensions.MONTHS_PER_YEAR))
            });

            return details;
        }
    }
}
