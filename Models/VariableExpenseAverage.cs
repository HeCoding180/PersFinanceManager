namespace PersFinanceManager.Models
{
    /// <summary>
    /// Calculates how much is spent on variable expenses in an average month.
    /// </summary>
    public static class VariableExpenseAverage
    {
        /// <summary>
        /// Selects the months the average is calculated from. The current month is not over yet and would make
        /// the average too low, so it is only used if there is no other one.
        /// </summary>
        /// <param name="months">First day of every month with expenses.</param>
        /// <param name="today">The current date.</param>
        public static IReadOnlySet<DateOnly> SelectMonths(IEnumerable<DateOnly> months, DateOnly today)
        {
            HashSet<DateOnly> selected = [.. months];

            if (selected.Count > 1)
                selected.Remove(GetMonth(today));

            return selected;
        }

        /// <summary>
        /// Calculates the average amount per month.
        /// </summary>
        /// <param name="expenses">Date and amount of all expenses.</param>
        /// <param name="today">The current date.</param>
        /// <returns>The amount as a positive number, or 0 if there are no expenses.</returns>
        public static decimal GetMonthlyAmount(IReadOnlyCollection<(DateOnly Date, decimal Amount)> expenses, DateOnly today)
        {
            IReadOnlySet<DateOnly> months = SelectMonths(expenses.Select(expense => GetMonth(expense.Date)), today);

            return months.Count == 0
                ? 0m
                : expenses.Where(expense => months.Contains(GetMonth(expense.Date))).Sum(expense => expense.Amount) / months.Count;
        }

        /// <summary>
        /// Gets the first day of the month a date belongs to.
        /// </summary>
        public static DateOnly GetMonth(DateOnly date) => new(date.Year, date.Month, 1);
    }
}
