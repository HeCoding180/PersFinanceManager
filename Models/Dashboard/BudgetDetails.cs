namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// Everything the <see cref="Models.Budget"/> is calculated from.
    /// </summary>
    public sealed record BudgetDetails
    {
        public IReadOnlyList<IncomeStream> IncomeStreams { get; init; } = [];

        public IReadOnlyList<StaticExpense> StaticExpenses { get; init; } = [];

        public IReadOnlyList<Saving> Savings { get; init; } = [];

        /// <summary>
        /// Gets the yearly average of the variable expenses as a positive number.
        /// </summary>
        public decimal YearlyVariableExpenses { get; init; }

        /// <summary>
        /// Gets the totals.
        /// </summary>
        /// <remarks>
        /// There are no investments yet. Set <see cref="Budget.Investments"/> here once they can be added.
        /// </remarks>
        public Budget Budget => new()
        {
            Income = IncomeStreams.Sum(stream => stream.GetYearlyBalance()),
            StaticExpenses = -StaticExpenses.Sum(expense => expense.GetYearlyBalance()),
            VariableExpenses = YearlyVariableExpenses,
            Savings = Savings.Sum(saving => saving.GetYearlyBalance())
        };
    }
}
