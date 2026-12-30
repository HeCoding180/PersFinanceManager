namespace PersFinanceManager.Models
{
    /// <summary>
    /// A recurring income, for example a salary. The amount is the income before any deductions.
    /// </summary>
    public sealed class IncomeStream : RecurringItem
    {
        public List<IncomeDeduction> Deductions { get; init; } = [];

        /// <remarks>
        /// This is negative if more is deducted than received.
        /// </remarks>
        protected override decimal GetBalancePerPeriod()
            => Amount - Deductions.Sum(deduction => deduction.GetAmount(Amount));
    }
}
