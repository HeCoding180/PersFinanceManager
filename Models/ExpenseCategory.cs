namespace PersFinanceManager.Models
{
    /// <summary>
    /// A user defined category for grouping expenses, for example insurance.
    /// </summary>
    public sealed class ExpenseCategory
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        public string Name { get; init; } = "";

        /// <summary>
        /// Gets the index of the <see cref="ItemColor"/> that identifies this category in the UI.
        /// </summary>
        public int ColorIndex { get; init; }

        /// <summary>
        /// Gets the icon that is displayed in the color of this category, or <see cref="ItemIcon.None"/> for a dot.
        /// </summary>
        public ItemIcon Icon { get; init; }

        /// <summary>
        /// Gets the position in the list of categories.
        /// </summary>
        public int SortOrder { get; init; }
    }
}
