namespace PersFinanceManager.Models
{
    /// <summary>
    /// The amount a saving contains after a number of years.
    /// </summary>
    /// <param name="Years">Number of years from now.</param>
    /// <param name="Amount">Amount saved by then.</param>
    public sealed record SavingProgress(int Years, decimal Amount);
}
