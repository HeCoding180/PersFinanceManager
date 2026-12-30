namespace PersFinanceManager.Import
{
    /// <summary>
    /// An expense read from a file.
    /// </summary>
    /// <param name="Date">The date.</param>
    /// <param name="Time">The time, or <see langword="null"/> if it is not known.</param>
    /// <param name="Beneficiary">Name of the recipient of the money. Empty if it is not known.</param>
    /// <param name="Description">Additional details.</param>
    /// <param name="Amount">The amount spent as a positive number.</param>
    public sealed record ImportedExpense(
        DateOnly Date, TimeOnly? Time, string Beneficiary, string Description, decimal Amount);
}
