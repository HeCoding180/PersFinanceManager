namespace PersFinanceManager.Models
{
    /// <summary>
    /// Links the payments of a beneficiary or with a certain description to something that is planned already,
    /// so they don't count as variable expenses as well.
    /// </summary>
    public abstract class PaymentLink : DescriptionFilter
    {
        /// <summary>
        /// Gets the id of the beneficiary, or <see langword="null"/> if the description is compared instead.
        /// </summary>
        public Guid? BeneficiaryId { get; init; }
    }
}
