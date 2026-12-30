using PersFinanceManager.Models;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// Selects the colors of new items.
    /// </summary>
    internal static class ColorSelector
    {
        /// <summary>
        /// Gets the color that is used the least, so the colors only repeat once all of them are used.
        /// </summary>
        /// <param name="usedColors">Indices of the colors of the existing items.</param>
        /// <returns>Index of the <see cref="ItemColor"/>.</returns>
        public static int GetNextColorIndex(IEnumerable<int> usedColors)
        {
            ILookup<int, int> usages = usedColors.ToLookup(color => color);
            return Enum.GetValues<ItemColor>().Select(color => (int)color).MinBy(color => usages[color].Count());
        }
    }
}
