namespace PersFinanceManager.Models
{
    /// <summary>
    /// A part of a total, for example the part of the total income that comes from one income stream.
    /// </summary>
    /// <param name="Id">Id of the item.</param>
    /// <param name="Name">Name of the item.</param>
    /// <param name="ColorIndex">
    /// Index of the <see cref="ItemColor"/> that identifies the item, or <see cref="NO_COLOR_INDEX"/>.
    /// </param>
    /// <param name="Share">Share of the total (0 to 1).</param>
    /// <param name="MonthlyAmount">Monthly amount, negative for expenses.</param>
    /// <param name="YearlyAmount">
    /// Yearly amount, negative for expenses. This is <see langword="null"/> if only a month is displayed.
    /// </param>
    /// <param name="Icon">Icon that identifies the item, or <see cref="ItemIcon.None"/> for a dot.</param>
    public sealed record BreakdownItem(
        Guid Id, string Name, int ColorIndex, double Share, decimal MonthlyAmount, decimal? YearlyAmount,
        ItemIcon Icon = ItemIcon.None)
    {
        /// <summary>
        /// Color index of items that don't have a color, for example expenses without a category.
        /// </summary>
        public const int NO_COLOR_INDEX = -1;
    }
}
