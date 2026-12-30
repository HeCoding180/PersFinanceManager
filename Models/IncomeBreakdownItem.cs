namespace PersFinanceManager.Models
{
    /// <summary>
    /// The part of the total income that comes from one income stream.
    /// </summary>
    /// <param name="IncomeStreamId">Id of the income stream.</param>
    /// <param name="Name">Name of the income stream.</param>
    /// <param name="ColorIndex">Index of the color that identifies the income stream.</param>
    /// <param name="Share">Share of the total income (0 to 1).</param>
    /// <param name="MonthlyIncome">Monthly income after deductions.</param>
    /// <param name="YearlyIncome">Yearly income after deductions.</param>
    public sealed record IncomeBreakdownItem(
        Guid IncomeStreamId, string Name, int ColorIndex, double Share, decimal MonthlyIncome, decimal YearlyIncome);
}
