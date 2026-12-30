namespace PersFinanceManager.Models
{
    /// <summary>
    /// Base class for everything that changes the balance regularly.
    /// </summary>
    public abstract class RecurringItem
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        public string Name { get; init; } = "";

        /// <summary>
        /// Gets the amount per period. This is a positive number for expenses as well.
        /// </summary>
        public decimal Amount { get; init; }

        /// <summary>
        /// Gets the length of a period in <see cref="PeriodUnit"/>, for example 2 for "every 2 weeks".
        /// </summary>
        public int PeriodCount { get; init; } = 1;

        public TimeUnit PeriodUnit { get; init; } = TimeUnit.Month;

        /// <summary>
        /// Gets the index of the <see cref="ItemColor"/> that identifies this item in the UI.
        /// </summary>
        public int ColorIndex { get; init; }

        /// <summary>
        /// Gets the position in the list.
        /// </summary>
        public int SortOrder { get; init; }

        /// <summary>
        /// Calculates by how much the item changes the balance per year. This is negative if money is spent.
        /// </summary>
        public decimal GetYearlyBalance() => GetBalancePerPeriod() * PeriodUnit.GetCountPerYear() / PeriodCount;

        /// <summary>
        /// Calculates by how much the item changes the balance every period. This is negative if money is spent.
        /// </summary>
        protected abstract decimal GetBalancePerPeriod();
    }
}
