using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Models;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Icon in the color of an expense category, or a dot if the category has no icon.
    /// </summary>
    public sealed partial class CategoryIcon : UserControl
    {
        public static readonly DependencyProperty ColorIndexProperty = DependencyProperty.Register(
            nameof(ColorIndex), typeof(int), typeof(CategoryIcon),
            new PropertyMetadata(0, (sender, _) => ((CategoryIcon)sender).UpdateColor()));

        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(ItemIcon), typeof(CategoryIcon),
            new PropertyMetadata(ItemIcon.None, (sender, _) => ((CategoryIcon)sender).UpdateIcon()));

        public CategoryIcon()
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

        public ItemIcon Icon
        {
            get => (ItemIcon)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        private void UpdateColor()
        {
            Dot.ColorIndex = ColorIndex;
            GlyphIcon.Foreground = ItemColors.CreateBrush(ColorIndex, ActualTheme);
        }

        private void UpdateIcon()
        {
            string? glyph = ItemIcons.GetGlyph(Icon);

            GlyphIcon.Glyph = glyph ?? "";
            GlyphIcon.Visibility = glyph is null ? Visibility.Collapsed : Visibility.Visible;
            Dot.Visibility = glyph is null ? Visibility.Visible : Visibility.Collapsed;
        }
    }
}
