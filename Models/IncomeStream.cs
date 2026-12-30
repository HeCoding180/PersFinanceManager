namespace PersFinanceManager.Models
{
    /// <summary>
    /// A recurring income, for example a salary.
    /// </summary>
    public sealed class IncomeStream
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        public string Name { get; init; } = "";

        /// <summary>
        /// Gets the amount that is received every period, before any deductions.
        /// </summary>
        public decimal Amount { get; init; }

        /// <summary>
        /// Gets the length of a period in <see cref="PeriodUnit"/>, for example 2 for "every 2 weeks".
        /// </summary>
        public int PeriodCount { get; init; } = 1;

        public TimeUnit PeriodUnit { get; init; } = TimeUnit.Month;

        /// <summary>
        /// Gets the index of the color that identifies this income in the UI.
        /// </summary>
        public int ColorIndex { get; init; }

        /// <summary>
        /// Gets the position in the list of incomes.
        /// </summary>
        public int SortOrder { get; init; }

        public List<IncomeDeduction> Deductions { get; init; } = [];

        /// <summary>
        /// Calculates the income per year after all deductions. This is negative if more is deducted than received.
        /// </summary>
        public decimal GetYearlyNet()
            => (Amount - Deductions.Sum(deduction => deduction.GetAmount(Amount)))
                * PeriodUnit.GetCountPerYear() / PeriodCount;
    }
}
