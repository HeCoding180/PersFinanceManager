using PersFinanceManager.Models;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// A selectable color.
    /// </summary>
    public sealed partial class ColorOption(ItemColor color)
    {
        public int ColorIndex { get; } = (int)color;

        public string Name { get; } = ResourceManager.GetString($"Colors/{color}");

        /// <summary>
        /// Read by screen readers.
        /// </summary>
        public override string ToString() => Name;
    }
}
