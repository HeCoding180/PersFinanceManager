using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using PersFinanceManager.Models;
using global::Windows.UI;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Defines how each <see cref="ItemColor"/> looks. The order keeps neighboring colors distinguishable for color blind users.
    /// </summary>
    internal static class ItemColors
    {
        private static readonly Color[] _light =
        [
            Rgb(0x25, 0x7D, 0xE0), // Blue
            Rgb(0xF4, 0x72, 0x30), // Orange
            Rgb(0x00, 0xB8, 0x94), // Aqua
            Rgb(0xF2, 0xA6, 0x00), // Yellow
            Rgb(0xEE, 0x7F, 0xAC), // Magenta
            Rgb(0x00, 0x8A, 0x17), // Green
            Rgb(0x6A, 0x4C, 0xE2), // Violet
            Rgb(0xEC, 0x46, 0x47)  // Red
        ];

        private static readonly Color[] _dark =
        [
            Rgb(0x33, 0x8C, 0xED),
            Rgb(0xE7, 0x66, 0x24),
            Rgb(0x00, 0xA8, 0x88),
            Rgb(0xD2, 0x8E, 0x05),
            Rgb(0xE2, 0x4D, 0x8B),
            Rgb(0x0A, 0xAC, 0x23),
            Rgb(0x98, 0x87, 0xEF),
            Rgb(0xEB, 0x62, 0x63)
        ];

        /// <summary>
        /// Used for items without a color. Readable in both themes.
        /// </summary>
        private static readonly Color _neutral = Rgb(0x8A, 0x8A, 0x8A);

        /// <summary>
        /// Creates a brush with the color of an item.
        /// </summary>
        /// <param name="colorIndex">Index of the <see cref="ItemColor"/>, or <see cref="BreakdownItem.NO_COLOR_INDEX"/>.</param>
        /// <param name="theme">Theme of the control the brush is used in.</param>
        public static SolidColorBrush CreateBrush(int colorIndex, ElementTheme theme)
        {
            if (colorIndex == BreakdownItem.NO_COLOR_INDEX)
                return new SolidColorBrush(_neutral);

            Color[] colors = theme == ElementTheme.Dark ? _dark : _light;
            return new SolidColorBrush(colors[colorIndex % colors.Length]);
        }

        private static Color Rgb(byte red, byte green, byte blue) => Color.FromArgb(byte.MaxValue, red, green, blue);
    }
}
