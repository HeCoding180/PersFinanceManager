using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.Foundation;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Arranges its children from left to right, with widths according to their shares. Unlike in a grid, all children
    /// start and end on whole pixels, so that the space between them is always the same.
    /// </summary>
    public sealed partial class ProportionalPanel : Panel
    {
        public static readonly DependencyProperty ShareProperty = DependencyProperty.RegisterAttached(
            "Share", typeof(double), typeof(ProportionalPanel), new PropertyMetadata(0.0));

        private XamlRoot? _observedRoot;
        private double _arrangedScale;

        public ProportionalPanel()
        {
            Loaded += (_, _) => ObserveRoot(XamlRoot);
            Unloaded += (_, _) => ObserveRoot(null);
        }

        /// <summary>
        /// Gets or sets the space between the children.
        /// </summary>
        public double Spacing { get; set; }

        /// <summary>
        /// Gets or sets the minimum width of every child.
        /// </summary>
        public double MinChildWidth { get; set; }

        public static double GetShare(UIElement element) => (double)element.GetValue(ShareProperty);

        public static void SetShare(UIElement element, double share) => element.SetValue(ShareProperty, share);

        protected override Size MeasureOverride(Size availableSize)
        {
            double height = 0;

            foreach (UIElement child in Children)
            {
                child.Measure(new Size(MinChildWidth, availableSize.Height));
                height = Math.Max(height, child.DesiredSize.Height);
            }

            double width = Children.Count * MinChildWidth + Math.Max(0, Children.Count - 1) * Spacing;
            return new Size(width, height);
        }

        protected override Size ArrangeOverride(Size finalSize)
        {
            double scale = XamlRoot?.RasterizationScale ?? 1;
            _arrangedScale = scale;

            int spacing = ToPixels(Spacing);
            int available = ToPixels(finalSize.Width) - Math.Max(0, Children.Count - 1) * spacing;
            int[] widths = PixelWidths.Split(Children.Select(GetShare).ToList(), available, ToPixels(MinChildWidth));
            int left = 0;

            for (int i = 0; i < widths.Length; i++)
            {
                Children[i].Arrange(new Rect(left / scale, 0, widths[i] / scale, finalSize.Height));
                left += widths[i] + spacing;
            }

            return finalSize;

            int ToPixels(double length) => (int)Math.Round(length * scale, MidpointRounding.AwayFromZero);
        }

        private void ObserveRoot(XamlRoot? root)
        {
            if (_observedRoot is not null)
                _observedRoot.Changed -= XamlRoot_Changed;

            _observedRoot = root;

            if (_observedRoot is not null)
                _observedRoot.Changed += XamlRoot_Changed;
        }

        private void XamlRoot_Changed(XamlRoot sender, XamlRootChangedEventArgs args)
        {
            // The size of a pixel changes when the window is moved to a screen with a different scaling.
            if (sender.RasterizationScale != _arrangedScale)
                InvalidateArrange();
        }
    }
}
