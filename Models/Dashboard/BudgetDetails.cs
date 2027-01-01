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
        /// Gets all variable expenses, including the ones of months that don't count for the average.
        /// </summary>
        public IReadOnlyList<CountedExpense> VariableExpenses { get; init; } = [];

        /// <summary>
        /// Gets the first day of every month the average of the variable expenses is calculated from.
        /// </summary>
        public IReadOnlySet<DateOnly> VariableMonths { get; init; } = new HashSet<DateOnly>();

        public IReadOnlyList<ExpenseCategory> Categories { get; init; } = [];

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
            VariableExpenses = GetYearlyAverage(VariableExpenses),
            Savings = Savings.Sum(saving => saving.GetYearlyBalance())
        };

        /// <summary>
        /// Calculates the yearly average of variable expenses.
        /// </summary>
        /// <param name="expenses">All or some of the <see cref="VariableExpenses"/>.</param>
        /// <returns>The amount as a positive number, or 0 if there are no expenses.</returns>
        public decimal GetYearlyAverage(IEnumerable<CountedExpense> expenses)
            => VariableMonths.Count == 0
                ? 0m
                : expenses
                    .Where(expense => VariableMonths.Contains(VariableExpenseAverage.GetMonth(expense.Date)))
                    .Sum(expense => expense.Amount) * TimeUnitExtensions.MONTHS_PER_YEAR / VariableMonths.Count;
    }
}
