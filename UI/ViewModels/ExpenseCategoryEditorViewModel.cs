using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Models;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for editing a copy of an expense category.
    /// </summary>
    /// <param name="category">The category to edit.</param>
    /// <param name="isNew">Whether the category doesn't exist yet.</param>
    public sealed partial class ExpenseCategoryEditorViewModel(ExpenseCategory category, bool isNew) : ObservableObject
    {
        public bool IsNew { get; } = isNew;

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasName))]
        public partial string Name { get; set; } = category.Name;

        public bool HasName => !string.IsNullOrWhiteSpace(Name);

        /// <summary>
        /// Gets or sets the selected <see cref="ItemColor"/>.
        /// </summary>
        [ObservableProperty]
        public partial int ColorIndex { get; set; } = category.ColorIndex;

        /// <summary>
        /// Gets the available colors, in the same order as the <see cref="ItemColor"/> enum.
        /// </summary>
        public IReadOnlyList<ColorOption> Colors { get; }
            = Enum.GetValues<ItemColor>().Select(color => new ColorOption(color)).ToList();

        public ExpenseCategory ToModel()
            => new()
            {
                Id = category.Id,
                Name = Name.Trim(),
                ColorIndex = Math.Max(0, ColorIndex),
                SortOrder = category.SortOrder
            };
    }
}
