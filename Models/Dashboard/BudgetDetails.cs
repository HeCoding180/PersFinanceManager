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
        /// Gets the id of an existing category, or an empty id if there is none or if it doesn't exist anymore.
        /// </summary>
        public Guid GetCategoryId(Guid? id) => Categories.FirstOrDefault(category => category.Id == id)?.Id ?? Guid.Empty;

        /// <summary>
        /// Gets the variable expenses that belong to a node.
        /// </summary>
        /// <param name="key">Key of the node.</param>
        /// <param name="focus">The focused part. Beneficiaries only contain the expenses of the focused category.</param>
        public IReadOnlyList<CountedExpense> GetVariableExpenses(BudgetNodeKey key, BudgetNodeKey? focus)
            => key.Type switch
            {
                BudgetNodeType.Expenses or BudgetNodeType.VariableExpenses => VariableExpenses,
                BudgetNodeType.Category => VariableExpenses.Where(expense => GetCategoryId(expense.CategoryId) == key.Id).ToList(),
                BudgetNodeType.Beneficiary => VariableExpenses
                    .Where(expense => (expense.Beneficiary?.Id ?? Guid.Empty) == key.Id)
                    .Where(expense => focus?.Type != BudgetNodeType.Category || GetCategoryId(expense.CategoryId) == focus.Value.Id)
                    .ToList(),
                _ => []
            };

        /// <summary>
        /// Splits variable expenses by month. The last month is the newest one with any variable expenses.
        /// </summary>
        /// <param name="expenses">All or some of the <see cref="VariableExpenses"/>.</param>
        /// <param name="maximumCount">Maximum number of months.</param>
        /// <returns>The months in chronological order, including the ones without expenses in between.</returns>
        public IReadOnlyList<MonthlyAmount> GetMonthlyAmounts(IReadOnlyCollection<CountedExpense> expenses, int maximumCount)
        {
            if (expenses.Count == 0)
                return [];

            DateOnly first = VariableExpenseAverage.GetMonth(VariableExpenses.Min(expense => expense.Date));
            DateOnly last = VariableExpenseAverage.GetMonth(VariableExpenses.Max(expense => expense.Date));
            int count = Math.Min(maximumCount, TimeUnit.Month.CountBetween(first, last) + 1);

            Dictionary<DateOnly, decimal> amounts = expenses
                .GroupBy(expense => VariableExpenseAverage.GetMonth(expense.Date))
                .ToDictionary(group => group.Key, group => group.Sum(expense => expense.Amount));

            return Enumerable.Range(1 - count, count)
                .Select(last.AddMonths)
                .Select(month => new MonthlyAmount(month, amounts.GetValueOrDefault(month), VariableMonths.Contains(month)))
                .ToList();
        }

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
