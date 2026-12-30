namespace PersFinanceManager.Models
{
    /// <summary>
    /// A part of a total, for example the part of the total income that comes from one income stream.
    /// </summary>
    /// <param name="Id">Id of the item.</param>
    /// <param name="Name">Name of the item.</param>
    /// <param name="ColorIndex">Index of the <see cref="ItemColor"/> that identifies the item.</param>
    /// <param name="Share">Share of the total (0 to 1).</param>
    /// <param name="MonthlyAmount">Monthly amount, negative for expenses.</param>
    /// <param name="YearlyAmount">Yearly amount, negative for expenses.</param>
    public sealed record BreakdownItem(
        Guid Id, string Name, int ColorIndex, double Share, decimal MonthlyAmount, decimal YearlyAmount);
}
