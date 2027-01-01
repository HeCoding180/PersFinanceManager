using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Models;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Icon or dot of an expense category on a dim background in the same color, which makes the color easier to recognize.
    /// </summary>
    public sealed partial class CategoryBadge : UserControl
    {
        public static readonly DependencyProperty ColorIndexProperty = DependencyProperty.Register(
            nameof(ColorIndex), typeof(int), typeof(CategoryBadge),
            new PropertyMetadata(0, (sender, _) => ((CategoryBadge)sender).UpdateBackground()));

        public static readonly DependencyProperty IconProperty = DependencyProperty.Register(
            nameof(Icon), typeof(ItemIcon), typeof(CategoryBadge), new PropertyMetadata(ItemIcon.None));

        public CategoryBadge()
        {
            InitializeComponent();

            ActualThemeChanged += (_, _) => UpdateBackground();
            UpdateBackground();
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

        private void UpdateBackground() => BackgroundBorder.Background = ItemColors.CreateBrush(ColorIndex, ActualTheme);
    }
}
