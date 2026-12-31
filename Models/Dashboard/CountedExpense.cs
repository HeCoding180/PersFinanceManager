namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// A variable expense that counts as such, so it is not a payment for a static expense or saving.
    /// </summary>
    /// <param name="Beneficiary">The beneficiary, or <see langword="null"/> if it is not known.</param>
    /// <param name="CategoryId">Id of the category, or <see langword="null"/> if there is none.</param>
    /// <param name="Date">The date of the payment.</param>
    /// <param name="Amount">The amount as a positive number.</param>
    public sealed record CountedExpense(Beneficiary? Beneficiary, Guid? CategoryId, DateOnly Date, decimal Amount);
}
