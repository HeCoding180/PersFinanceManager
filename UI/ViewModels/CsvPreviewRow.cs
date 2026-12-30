using PersFinanceManager.Import;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// An expense in the preview of the import dialog.
    /// </summary>
    public sealed partial class CsvPreviewRow(ImportedExpense expense)
    {
        public string Beneficiary { get; } = expense.Beneficiary;

        public string Description { get; } = expense.Description;

        public string Date { get; } = ExpenseDateFormatter.Format(expense.Date, expense.Time);

        public string Balance { get; } = AmountFormatter.Format(-expense.Amount);
    }
}
