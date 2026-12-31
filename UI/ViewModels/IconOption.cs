using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// A selectable icon, displayed in the currently selected color.
    /// </summary>
    public sealed partial class IconOption(ItemIcon icon, int colorIndex) : ObservableObject
    {
        public ItemIcon Icon { get; } = icon;

        public string Name { get; } = ResourceManager.GetString($"Icons/{icon}");

        [ObservableProperty]
        public partial int ColorIndex { get; set; } = colorIndex;

        /// <summary>
        /// Read by screen readers.
        /// </summary>
        public override string ToString() => Name;
    }
}
