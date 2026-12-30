namespace PersFinanceManager.Models
{
    /// <summary>
    /// Somebody who received money, for example a grocery store.
    /// </summary>
    public sealed class Beneficiary
    {
        public Guid Id { get; init; } = Guid.NewGuid();

        public string Name { get; init; } = "";

        /// <summary>
        /// Gets the id of the <see cref="ExpenseCategory"/> of all expenses of this beneficiary that don't have their own one,
        /// or <see langword="null"/> if there is none.
        /// </summary>
        public Guid? CategoryId { get; init; }
    }
}
