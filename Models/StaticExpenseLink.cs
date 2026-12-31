namespace PersFinanceManager.Models
{
    /// <summary>
    /// Links payments to a static expense.
    /// </summary>
    public sealed class StaticExpenseLink : PaymentLink
    {
        public Guid StaticExpenseId { get; init; }
    }
}
