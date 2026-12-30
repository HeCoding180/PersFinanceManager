using System.Text.RegularExpressions;

namespace PersFinanceManager.Import
{
    /// <summary>
    /// Converts the rows of a CSV file to expenses.
    /// </summary>
    internal static partial class ExpenseReader
    {
        /// <param name="rows">All rows of the file.</param>
        /// <param name="format">Defines how the rows are interpreted.</param>
        public static ImportResult Read(IReadOnlyList<string[]> rows, CsvFormat format)
        {
            List<ImportedExpense> expenses = [];
            int receivedCount = 0;
            int invalidCount = 0;

            foreach (string[] row in rows.Skip(format.HeaderRow))
            {
                if (row.All(string.IsNullOrEmpty))
                    continue;

                string amountText = CsvReader.GetCell(row, format.AmountColumn);
                decimal amount = 0;

                if (!DateParser.TryParse(
                        CsvReader.GetCell(row, format.DateColumn), format.DateOrder, out DateOnly date, out TimeOnly? time)
                    || (amountText.Length > 0 && !AmountParser.TryParse(amountText, format.DecimalSeparator, out amount)))
                {
                    invalidCount++;
                    continue;
                }

                if (format.ExpenseSign == ExpenseSign.Negative)
                    amount = -amount;

                // The amount is empty if the money was received and there are separate columns for both directions.
                if (amount <= 0)
                {
                    receivedCount++;
                    continue;
                }

                if (DateParser.TryParseTime(CsvReader.GetCell(row, format.TimeColumn), out TimeOnly separateTime))
                    time = separateTime;

                expenses.Add(new ImportedExpense(
                    date,
                    time,
                    CleanText(CsvReader.GetCell(row, format.BeneficiaryColumn)),
                    CleanText(CsvReader.GetCell(row, format.DescriptionColumn)),
                    amount));
            }

            return new ImportResult(RemoveMeaninglessTimes(expenses), receivedCount, invalidCount);
        }

        /// <summary>
        /// Some files contain midnight for every expense, as the time is not known.
        /// </summary>
        private static List<ImportedExpense> RemoveMeaninglessTimes(List<ImportedExpense> expenses)
            => expenses.Exists(expense => expense.Time is TimeOnly time && time != TimeOnly.MinValue)
                ? expenses
                : expenses.ConvertAll(expense => expense with { Time = null });

        private static string CleanText(string text) => WhitespaceRegex().Replace(text, " ").Trim();

        [GeneratedRegex(@"\s+")]
        private static partial Regex WhitespaceRegex();
    }
}
