namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// Shows where the income comes from and what it is used for.
    /// </summary>
    /// <param name="Nodes">All nodes. The ones in the same column are in display order from top to bottom.</param>
    /// <param name="Flows">The connections between the nodes.</param>
    /// <param name="YearlyIncome">The yearly income the shares are calculated from.</param>
    public sealed record BudgetGraph(
        IReadOnlyList<BudgetNode> Nodes, IReadOnlyList<BudgetFlow> Flows, decimal YearlyIncome)
    {
        public static BudgetGraph Empty { get; } = new([], [], 0m);

        /// <summary>
        /// Gets the share of the income, or <see langword="null"/> if there is no income.
        /// </summary>
        public double? GetIncomeShare(BudgetNode node)
            => YearlyIncome > 0 ? (double)(node.YearlyAmount / YearlyIncome) : null;
    }
}
