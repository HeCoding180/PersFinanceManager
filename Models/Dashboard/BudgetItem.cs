namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// The part of an item that belongs to one parent. An item has several parts if it belongs to several parents,
    /// for example a category with static and variable expenses.
    /// </summary>
    /// <param name="Key">Key of the item.</param>
    /// <param name="Parent">Key of the node the item is connected to.</param>
    /// <param name="YearlyAmount">Yearly amount of this part.</param>
    /// <param name="ColorIndex">Color of the item.</param>
    /// <param name="Name">Name of the item, or <see langword="null"/> if it has none.</param>
    /// <param name="Icon">Icon of the item.</param>
    internal sealed record BudgetItem(
        BudgetNodeKey Key, BudgetNodeKey Parent, decimal YearlyAmount, int ColorIndex, string? Name,
        ItemIcon Icon = ItemIcon.None);
}
