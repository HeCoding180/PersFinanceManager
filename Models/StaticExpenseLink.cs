namespace PersFinanceManager.Models
{
    /// <summary>
    /// Links the payments of a beneficiary or with a certain description to a static expense,
    /// so they don't count as variable expenses as well.
    /// </summary>
    public sealed class StaticExpenseLink : DescriptionFilter
    {
        public Guid StaticExpenseId { get; init; }

        /// <summary>
        /// Gets the id of the beneficiary, or <see langword="null"/> if the description is compared instead.
        /// </summary>
        public Guid? BeneficiaryId { get; init; }
    }
}
