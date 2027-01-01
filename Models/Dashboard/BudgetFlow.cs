namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// Money that goes from one <see cref="BudgetNode"/> to another one further to the right.
    /// </summary>
    /// <param name="Source">Key of the node the money comes from.</param>
    /// <param name="Target">Key of the node the money goes to.</param>
    /// <param name="YearlyAmount">Yearly amount, always positive.</param>
    public sealed record BudgetFlow(BudgetNodeKey Source, BudgetNodeKey Target, decimal YearlyAmount);
}
