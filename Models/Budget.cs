namespace PersFinanceManager.Models
{
    /// <summary>
    /// The income and everything it is used for, as yearly averages. All amounts are positive, except for an income
    /// with more deductions than income.
    /// </summary>
    public sealed record Budget
    {
        /// <summary>
        /// Gets the income after deductions.
        /// </summary>
        public decimal Income { get; init; }

        public decimal StaticExpenses { get; init; }

        public decimal VariableExpenses { get; init; }

        public decimal Expenses => StaticExpenses + VariableExpenses;

        public decimal Savings { get; init; }

        public decimal Investments { get; init; }

        /// <summary>
        /// Gets the unused part of the income. This is negative if more money is used than received.
        /// </summary>
        public decimal Leftover => Income - Expenses - Savings - Investments;
    }
}
