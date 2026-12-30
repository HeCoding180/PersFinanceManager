using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Dot in the color of an item.
    /// </summary>
    public sealed partial class ColorDot : UserControl
    {
        public static readonly DependencyProperty ColorIndexProperty = DependencyProperty.Register(
            nameof(ColorIndex), typeof(int), typeof(ColorDot),
            new PropertyMetadata(0, (sender, _) => ((ColorDot)sender).UpdateColor()));

        public ColorDot()
        {
            InitializeComponent();

            ActualThemeChanged += (_, _) => UpdateColor();
            UpdateColor();
        }

        public int ColorIndex
        {
            get => (int)GetValue(ColorIndexProperty);
            set => SetValue(ColorIndexProperty, value);
        }

        private void UpdateColor() => Dot.Fill = ItemColors.CreateBrush(ColorIndex, ActualTheme);
    }
}
