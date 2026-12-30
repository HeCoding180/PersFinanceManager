namespace PersFinanceManager.Import
{
    /// <summary>
    /// The content of a file.
    /// </summary>
    /// <param name="Expenses">All expenses.</param>
    /// <param name="ReceivedCount">Number of rows with money that was received instead of spent.</param>
    /// <param name="InvalidCount">Number of rows without a valid date or amount.</param>
    public sealed record ImportResult(IReadOnlyList<ImportedExpense> Expenses, int ReceivedCount, int InvalidCount);
}
