namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// Defines what a <see cref="BudgetNode"/> stands for.
    /// </summary>
    public enum BudgetNodeType
    {
        IncomeStream,

        /// <summary>All income streams together.</summary>
        Income,

        /// <summary>The part of the used money that is not covered by the income.</summary>
        Shortfall,

        Expenses,
        StaticExpenses,
        VariableExpenses,
        Savings,
        Investments,

        /// <summary>The unused part of the income.</summary>
        Leftover
    }
}
