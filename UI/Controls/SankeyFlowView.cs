using global::Windows.Foundation;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using PersFinanceManager.Models.Dashboard;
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

        private readonly PathFigure _figure = new() { IsClosed = true };
        private readonly BezierSegment _top = new();
        private readonly LineSegment _end = new();
        private readonly BezierSegment _bottom = new();

        /// <summary>
        /// Creates the band. It is not visible until <see cref="Arrange"/> is called.
        /// </summary>
        public SankeyFlowView(BudgetNode source, BudgetNode target, ElementTheme theme)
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

            Element.Opacity = FLOW_OPACITY * layout.Opacity;
        }
    }
}
