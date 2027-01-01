namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// The variable expenses of a single month.
    /// </summary>
    /// <param name="Month">The first day of the month.</param>
    /// <param name="Amount">The amount as a positive number.</param>
    /// <param name="IsInAverage">Whether the average is calculated from this month, unlike from one that is not over yet.</param>
    public sealed record MonthlyAmount(DateOnly Month, decimal Amount, bool IsInAverage);
}
