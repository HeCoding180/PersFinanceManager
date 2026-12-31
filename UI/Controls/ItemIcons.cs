using PersFinanceManager.Models;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Defines how each <see cref="ItemIcon"/> looks. The glyphs exist in the icon fonts of both Windows 10 and Windows 11.
    /// </summary>
    internal static class ItemIcons
    {
        /// <summary>
        /// Gets the glyph of an icon in the <c>SymbolThemeFontFamily</c>.
        /// </summary>
        /// <returns>The glyph, or <see langword="null"/> if a dot should be displayed instead.</returns>
        public static string? GetGlyph(ItemIcon icon)
            => icon switch
            {
                ItemIcon.Home => "\uE80F",
                ItemIcon.Car => "\uE804",
                ItemIcon.Bus => "\uE806",
                ItemIcon.Train => "\uE7C0",
                ItemIcon.Airplane => "\uE709",
                ItemIcon.Parking => "\uE811",
                ItemIcon.Walk => "\uE805",
                ItemIcon.ShoppingCart => "\uE7BF",
                ItemIcon.Shop => "\uE719",
                ItemIcon.Package => "\uE7B8",
                ItemIcon.Tag => "\uE8EC",
                ItemIcon.Cafe => "\uEC32",
                ItemIcon.Health => "\uE95E",
                ItemIcon.Heart => "\uEB51",
                ItemIcon.Shield => "\uEA18",
                ItemIcon.Person => "\uE77B",
                ItemIcon.People => "\uE716",
                ItemIcon.Education => "\uE7BE",
                ItemIcon.Library => "\uE8F1",
                ItemIcon.Work => "\uE821",
                ItemIcon.Bank => "\uE825",
                ItemIcon.PaymentCard => "\uE8C7",
                ItemIcon.Calculator => "\uE8EF",
                ItemIcon.Document => "\uE8A5",
                ItemIcon.Electricity => "\uE945",
                ItemIcon.Lightbulb => "\uEA80",
                ItemIcon.Water => "\uEB42",
                ItemIcon.Fire => "\uECAD",
                ItemIcon.Repair => "\uE90F",
                ItemIcon.Wifi => "\uE701",
                ItemIcon.Phone => "\uE717",
                ItemIcon.CellPhone => "\uE8EA",
                ItemIcon.Computer => "\uE977",
                ItemIcon.Cloud => "\uE753",
                ItemIcon.Television => "\uE7F4",
                ItemIcon.Movie => "\uE8B2",
                ItemIcon.Music => "\uEC4F",
                ItemIcon.Game => "\uE7FC",
                ItemIcon.Camera => "\uE722",
                ItemIcon.Color => "\uE790",
                ItemIcon.Globe => "\uE774",
                ItemIcon.Calendar => "\uE787",
                ItemIcon.Lock => "\uE72E",
                ItemIcon.Star => "\uE734",
                ItemIcon.Smiley => "\uE899",
                _ => null
            };
    }
}
