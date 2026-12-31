namespace PersFinanceManager.Models
{
    /// <summary>
    /// Links payments to a saving, for example the transfers to a savings account.
    /// </summary>
    public sealed class SavingLink : PaymentLink
    {
        public Guid SavingId { get; init; }
    }
}
