namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// Identifies a <see cref="BudgetNode"/>, also after the graph was created again.
    /// </summary>
    /// <param name="Type">What the node stands for.</param>
    /// <param name="Id">Id of the displayed item, or an empty id if there is only one node of this type.</param>
    public readonly record struct BudgetNodeKey(BudgetNodeType Type, Guid Id = default);
}
