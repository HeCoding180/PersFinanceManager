using PersFinanceManager.Import;

namespace PersFinanceManager.Configuration
{
    /// <summary>
    /// The format of the last imported CSV file. It is used again for files with the same column names.
    /// </summary>
    public sealed record CsvImportConfig
    {
        public string[] ColumnNames { get; init; } = [];

        public CsvFormat Format { get; init; } = new();
    }
}
