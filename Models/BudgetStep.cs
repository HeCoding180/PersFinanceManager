namespace PersFinanceManager.Models
{
    /// <summary>
    /// A part of a <see cref="Budget"/> and its position in the chart.
    /// </summary>
    /// <param name="Type">The displayed part.</param>
    /// <param name="YearlyAmount">Yearly amount, negative for everything the income is used for.</param>
    /// <param name="Share">
    /// Share of the income, or <see langword="null"/> if there is no income. Only negative for a negative leftover.
    /// </param>
    /// <param name="Start">Position at which the bar starts (0 to 1).</param>
    /// <param name="End">Position at which the bar ends (0 to 1).</param>
    public sealed record BudgetStep(BudgetStepType Type, decimal YearlyAmount, double? Share, double Start, double End)
    {
        public decimal MonthlyAmount => YearlyAmount / TimeUnitExtensions.MONTHS_PER_YEAR;
    }
}
