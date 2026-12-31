using PersFinanceManager.Models;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// A selectable expense category.
    /// </summary>
    /// <param name="id">Id of the category, or <see langword="null"/> for the entry that stands for no category.</param>
    /// <param name="name">The displayed name.</param>
    /// <param name="colorIndex">Index of the color. Not used if there is no category.</param>
    /// <param name="icon">Icon that is displayed instead of a dot.</param>
    public sealed partial class ExpenseCategoryOption(Guid? id, string name, int colorIndex, ItemIcon icon)
    {
        public Guid? Id { get; } = id;

        public string Name { get; } = name;

        public int ColorIndex { get; } = colorIndex;

        public ItemIcon Icon { get; } = icon;

        public bool HasColor => Id is not null;

        /// <summary>
        /// Read by screen readers.
        /// </summary>
        public override string ToString() => Name;
    }
}
