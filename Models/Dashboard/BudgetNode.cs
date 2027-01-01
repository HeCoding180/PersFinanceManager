namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// An amount in the <see cref="BudgetGraph"/>, for example an income stream or all savings together.
    /// </summary>
    /// <param name="Key">Identifies the node.</param>
    /// <param name="Column">Position from left to right, starting at 0.</param>
    /// <param name="YearlyAmount">Yearly amount, always positive.</param>
    /// <param name="ColorIndex">
    /// Index of the <see cref="ItemColor"/> that identifies the node, or <see cref="BreakdownItem.NO_COLOR_INDEX"/>.
    /// </param>
    /// <param name="Name">Name entered by the user, or <see langword="null"/> if the type describes the node already.</param>
    /// <param name="Icon">Icon that identifies the node, or <see cref="ItemIcon.None"/>.</param>
    /// <param name="ItemCount">Number of items the node stands for. More than 1 for combined items only.</param>
    /// <param name="IsExpandable">Whether more details can be displayed by opening the node.</param>
    public sealed record BudgetNode(
        BudgetNodeKey Key, int Column, decimal YearlyAmount, int ColorIndex, string? Name = null,
        ItemIcon Icon = ItemIcon.None, int ItemCount = 1, bool IsExpandable = false)
    {
        public decimal MonthlyAmount => YearlyAmount / TimeUnitExtensions.MONTHS_PER_YEAR;
    }
}
