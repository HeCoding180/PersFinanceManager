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
        Leftover,

        /// <summary>A single static expense.</summary>
        StaticExpense,

        /// <summary>All variable expenses of a beneficiary. The id is empty if the beneficiary is not known.</summary>
        Beneficiary,

        /// <summary>The id is empty for expenses without a category.</summary>
        Category,

        /// <summary>A single saving.</summary>
        Saving,

        /// <summary>The smallest items of a column that has too many of them.</summary>
        Other,

        /// <summary>The same as <see cref="Other"/> for a column of categories.</summary>
        OtherCategories
    }
}
