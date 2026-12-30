namespace PersFinanceManager.Models
{
    /// <summary>
    /// A recurring expense with a predictable amount, for example an insurance or a subscription.
    /// </summary>
    public sealed class StaticExpense : RecurringItem
    {
        /// <summary>
        /// Gets the id of the <see cref="ExpenseCategory"/>, or <see langword="null"/> if there is none.
        /// </summary>
        public Guid? CategoryId { get; init; }

        /// <summary>
        /// Gets a date on which the expense is due, or <see langword="null"/> if it is not known.
        /// The other due dates are calculated from it (see <see cref="GetNextDueDate"/>).
        /// </summary>
        public DateOnly? DueDate { get; init; }

        /// <summary>
        /// Calculates the first due date that is not in the past.
        /// </summary>
        /// <param name="today">The current date.</param>
        /// <returns>The date, or <see langword="null"/> if there is no <see cref="DueDate"/>.</returns>
        public DateOnly? GetNextDueDate(DateOnly today)
        {
            if (DueDate is not DateOnly dueDate || dueDate >= today)
                return DueDate;

            // Always start at the entered date, so an expense due on the 31st is not moved to the 28th after February.
            int periods = PeriodUnit.CountBetween(dueDate, today) / PeriodCount;
            DateOnly next = PeriodUnit.AddTo(dueDate, periods * PeriodCount);

            return next >= today ? next : PeriodUnit.AddTo(dueDate, (periods + 1) * PeriodCount);
        }

        protected override decimal GetBalancePerPeriod() => -Amount;
    }
}
