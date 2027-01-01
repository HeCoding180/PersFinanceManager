namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// Defines how the user gets from one part of the <see cref="BudgetGraph"/> to another one.
    /// </summary>
    public static class BudgetNavigation
    {
        /// <summary>
        /// Gets whether the graph can focus on a part to show its details.
        /// </summary>
        public static bool CanFocus(BudgetNodeType type)
            => type is BudgetNodeType.Expenses or BudgetNodeType.StaticExpenses or BudgetNodeType.VariableExpenses
                or BudgetNodeType.Savings or BudgetNodeType.Category;

        /// <summary>
        /// Gets the parts that lead to the focused one, which is the last entry. This is empty for the overview.
        /// </summary>
        public static IReadOnlyList<BudgetNodeKey> GetPath(BudgetNodeKey? focus)
            => focus switch
            {
                null => [],
                { Type: BudgetNodeType.StaticExpenses or BudgetNodeType.VariableExpenses or BudgetNodeType.Category }
                    => new[] { new BudgetNodeKey(BudgetNodeType.Expenses), focus.Value },
                _ => new[] { focus.Value }
            };

        /// <summary>
        /// Gets the part one level above, or <see langword="null"/> for the overview.
        /// </summary>
        public static BudgetNodeKey? GetParent(BudgetNodeKey focus)
            => GetPath(focus) is [.., BudgetNodeKey parent, _] ? parent : null;
    }
}
