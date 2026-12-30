namespace PersFinanceManager.Import
{
    /// <summary>
    /// Describes how the expenses are stored in a CSV file. The columns are zero-based indices.
    /// </summary>
    public sealed record CsvFormat
    {
        public char Delimiter { get; init; } = ';';

        /// <summary>
        /// Gets the number of the row that contains the column names, or 0 if there is none.
        /// The rows before it are ignored, as many banks add information about the account there.
        /// </summary>
        public int HeaderRow { get; init; } = 1;

        public int? DateColumn { get; init; }

        /// <summary>
        /// Gets the column containing the time, if it is not part of the date.
        /// </summary>
        public int? TimeColumn { get; init; }

        public int? BeneficiaryColumn { get; init; }

        public int? DescriptionColumn { get; init; }

        public int? AmountColumn { get; init; }

        public DateOrder DateOrder { get; init; }

        public DecimalSeparator DecimalSeparator { get; init; }

        public ExpenseSign ExpenseSign { get; init; }
    }
}
