namespace PersFinanceManager.Import
{
    /// <summary>
    /// Finds expenses that were already imported, so files with overlapping time frames can be imported.
    /// </summary>
    internal static class DuplicateFilter
    {
        /// <summary>
        /// Gets the expenses that don't exist yet. If an expense occurs more often in the file than it already exists,
        /// the additional ones are new, for example a second identical purchase on the same day.
        /// </summary>
        public static List<ImportedExpense> GetNew(
            IEnumerable<ImportedExpense> imported, IEnumerable<ImportedExpense> existing)
        {
            Dictionary<ImportedExpense, int> remaining = existing.CountBy(GetKey).ToDictionary();
            List<ImportedExpense> result = [];

            foreach (ImportedExpense expense in imported)
            {
                ImportedExpense key = GetKey(expense);

                if (remaining.TryGetValue(key, out int count) && count > 0)
                    remaining[key] = count - 1;
                else
                    result.Add(expense);
            }

            return result;
        }

        /// <remarks>
        /// The same text can be imported as the beneficiary or as the description, depending on the selected columns.
        /// </remarks>
        private static ImportedExpense GetKey(ImportedExpense expense)
            => expense with
            {
                Time = null,
                Beneficiary = "",
                Description = $"{expense.Beneficiary} {expense.Description}".Trim().ToUpperInvariant()
            };
    }
}
