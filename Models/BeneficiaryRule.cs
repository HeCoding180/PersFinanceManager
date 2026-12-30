namespace PersFinanceManager.Models
{
    /// <summary>
    /// Assigns a beneficiary to all variable expenses with a certain description.
    /// </summary>
    public sealed class BeneficiaryRule : DescriptionFilter
    {
        public Guid BeneficiaryId { get; init; }
    }
}
