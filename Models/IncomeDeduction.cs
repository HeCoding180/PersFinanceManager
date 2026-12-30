namespace PersFinanceManager.Models
{
    /// <summary>
    /// Something that is deducted from an income, for example a tax or an insurance.
    /// </summary>
    public sealed class IncomeDeduction
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        public Guid IncomeStreamId { get; init; }

        public string Name { get; init; } = "";

        public DeductionType Type { get; init; } = DeductionType.Percentage;

        /// <summary>
        /// Gets the percentage (0 to 100) or the amount, depending on <see cref="Type"/>.
        /// </summary>
        public decimal Value { get; init; }

        /// <summary>
        /// Gets the position in the list of deductions.
        /// </summary>
        public int SortOrder { get; init; }

        /// <summary>
        /// Calculates the deducted amount.
        /// </summary>
        /// <param name="grossAmount">The income before any deductions.</param>
        public decimal GetAmount(decimal grossAmount)
            => Type == DeductionType.Percentage ? grossAmount * Value / 100m : Value;
    }
}
