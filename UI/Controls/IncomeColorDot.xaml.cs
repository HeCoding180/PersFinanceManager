using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Dot in the color of an income stream.
    /// </summary>
    public sealed partial class IncomeColorDot : UserControl
    {
        public static readonly DependencyProperty ColorIndexProperty = DependencyProperty.Register(
            nameof(ColorIndex), typeof(int), typeof(IncomeColorDot),
            new PropertyMetadata(0, (sender, _) => ((IncomeColorDot)sender).UpdateColor()));

        public IncomeColorDot()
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

        private void UpdateColor() => Dot.Fill = IncomeColors.CreateBrush(ColorIndex, ActualTheme);
    }
}
