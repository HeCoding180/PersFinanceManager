using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Configuration;
using PersFinanceManager.Import;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for importing expenses from a CSV file. The format is detected, but can be changed by the user.
    /// </summary>
    public sealed partial class CsvImportViewModel : ObservableObject
    {
        //   ---   Constants   ---

        public const double MAXIMUM_HEADER_ROW = 1000;

        private const int PREVIEW_COUNT = 5;

        //   ---   Private Fields   ---

        /// <summary>
        /// The selectable delimiters. Same order as in the dialog.
        /// </summary>
        private static readonly char[] _delimiters = [';', ',', '\t', '|'];

        private readonly string _text;
        private readonly IReadOnlyList<ImportedExpense> _existingExpenses;

        private List<string[]> _rows = [];
        private ImportResult _result = new([], 0, 0);
        private List<DateOnly> _availableMonths = [];

        /// <summary>
        /// Set while several values are changed at once, so the file is only read again afterwards.
        /// </summary>
        private bool _isUpdating;

        /// <param name="fileName">The displayed name of the file.</param>
        /// <param name="text">Content of the file.</param>
        /// <param name="existingExpenses">The expenses that were imported before. They are not imported again.</param>
        public CsvImportViewModel(string fileName, string text, IReadOnlyList<ImportedExpense> existingExpenses)
        {
            FileName = fileName;
            _text = text;
            _existingExpenses = existingExpenses;

            ApplyFormat(FindSavedFormat() ?? CsvFormatDetector.Detect(text));
            SelectWholeTimeFrame();

            IsFormatExpanded = _result.Expenses.Count == 0;
        }

        //   ---   Properties   ---

        public string FileName { get; }

        /// <summary>
        /// Gets the expenses that will be imported.
        /// </summary>
        public IReadOnlyList<ImportedExpense> NewExpenses { get; private set; } = [];

        // Time frame

        /// <summary>
        /// Gets or sets the selected <see cref="ImportPeriod"/>.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsMonthSelected))]
        [NotifyPropertyChangedFor(nameof(IsCustomSelected))]
        public partial int PeriodIndex { get; set; }

        public bool IsMonthSelected => PeriodIndex == (int)ImportPeriod.Month;

        public bool IsCustomSelected => PeriodIndex == (int)ImportPeriod.Custom;

        /// <summary>
        /// Gets the names of the months the file contains, starting with the newest one.
        /// </summary>
        [ObservableProperty]
        public partial IReadOnlyList<string> Months { get; private set; } = [];

        /// <summary>
        /// Gets or sets the selected entry of <see cref="Months"/>.
        /// </summary>
        [ObservableProperty]
        public partial int MonthIndex { get; set; }

        /// <summary>
        /// Gets or sets the first day of a custom time frame, or <see langword="null"/> for no limit.
        /// </summary>
        [ObservableProperty]
        public partial DateTimeOffset? StartDate { get; set; }

        /// <summary>
        /// Gets or sets the last day of a custom time frame, or <see langword="null"/> for no limit.
        /// </summary>
        [ObservableProperty]
        public partial DateTimeOffset? EndDate { get; set; }

        // Columns. The first entry of the list stands for a column that doesn't exist.

        [ObservableProperty]
        public partial IReadOnlyList<string> Columns { get; private set; } = [];

        [ObservableProperty]
        public partial int DateColumnIndex { get; set; }

        [ObservableProperty]
        public partial int TimeColumnIndex { get; set; }

        [ObservableProperty]
        public partial int BeneficiaryColumnIndex { get; set; }

        [ObservableProperty]
        public partial int DescriptionColumnIndex { get; set; }

        [ObservableProperty]
        public partial int AmountColumnIndex { get; set; }

        // Format

        /// <summary>
        /// Gets or sets whether the format options are visible. They are only needed if the detection failed.
        /// </summary>
        [ObservableProperty]
        public partial bool IsFormatExpanded { get; set; }

        [ObservableProperty]
        public partial int DelimiterIndex { get; set; }

        /// <summary>
        /// Gets or sets the number of the row with the column names, or 0 if there is none.
        /// This is <see cref="double.NaN"/> while the number box is empty.
        /// </summary>
        [ObservableProperty]
        public partial double HeaderRow { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="DateOrder"/>.
        /// </summary>
        [ObservableProperty]
        public partial int DateOrderIndex { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="DecimalSeparator"/>.
        /// </summary>
        [ObservableProperty]
        public partial int DecimalSeparatorIndex { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="ExpenseSign"/>.
        /// </summary>
        [ObservableProperty]
        public partial int ExpenseSignIndex { get; set; }

        // Result

        /// <summary>
        /// Gets the first expenses that will be imported.
        /// </summary>
        [ObservableProperty]
        public partial IReadOnlyList<CsvPreviewRow> Preview { get; private set; } = [];

        /// <summary>
        /// Gets the number and total of the expenses that will be imported.
        /// </summary>
        [ObservableProperty]
        public partial string Summary { get; private set; } = "";

        /// <summary>
        /// Gets how many rows are not imported and why.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasIgnoredRows))]
        public partial string IgnoredRows { get; private set; } = "";

        public bool HasIgnoredRows => IgnoredRows.Length > 0;

        [ObservableProperty]
        public partial bool CanImport { get; private set; }

        //   ---   Public Methods   ---

        /// <summary>
        /// Saves the format, so it is used again for the next file with the same column names.
        /// </summary>
        public void SaveFormat()
        {
            CsvFormat format = GetFormat();

            if (GetColumnNames(format.HeaderRow) is { Length: > 0 } names)
                ConfigManager.Config.CsvImport = new CsvImportConfig { ColumnNames = names, Format = format };
        }

        //   ---   Private Methods   ---

        private static DateOnly GetMonth(ImportedExpense expense) => new(expense.Date.Year, expense.Date.Month, 1);

        private static DateOnly? ToDate(DateTimeOffset? date)
            => date is DateTimeOffset value ? DateOnly.FromDateTime(value.DateTime) : null;

        /// <remarks>
        /// Noon exists on every day, unlike midnight when the daylight saving time starts.
        /// </remarks>
        private static DateTimeOffset ToDateTime(DateOnly date) => new(date.ToDateTime(new TimeOnly(12, 0)));

        private static int ToIndex(int? column) => column is int value ? value + 1 : 0;

        private static int? ToColumn(int index) => index > 0 ? index - 1 : null;

        private string[] GetColumnNames(int headerRow) => headerRow > 0 ? _rows.ElementAtOrDefault(headerRow - 1) ?? [] : [];

        /// <summary>
        /// Gets the format of the last import if this file has the same columns.
        /// </summary>
        private CsvFormat? FindSavedFormat()
        {
            if (ConfigManager.Config.CsvImport is not { ColumnNames.Length: > 0 } saved)
                return null;

            // The number of rows before the column names can be different in every file.
            List<string[]> rows = CsvReader.Parse(_text, saved.Format.Delimiter);
            int index = rows.FindIndex(row => row.SequenceEqual(saved.ColumnNames));

            if (index < 0)
                return null;

            CsvFormat format = saved.Format with { HeaderRow = index + 1 };
            CsvFormat detected = CsvFormatDetector.DetectColumns(rows, format);

            // Previous versions used the description as the beneficiary if there was no other text.
            return format.DescriptionColumn is null && detected.BeneficiaryColumn is null
                && detected.DescriptionColumn == format.BeneficiaryColumn
                ? format with { BeneficiaryColumn = null, DescriptionColumn = format.BeneficiaryColumn }
                : format;
        }

        private CsvFormat GetFormat()
            => new()
            {
                Delimiter = _delimiters[Math.Max(0, DelimiterIndex)],
                HeaderRow = double.IsNaN(HeaderRow) ? 0 : (int)HeaderRow,
                DateColumn = ToColumn(DateColumnIndex),
                TimeColumn = ToColumn(TimeColumnIndex),
                BeneficiaryColumn = ToColumn(BeneficiaryColumnIndex),
                DescriptionColumn = ToColumn(DescriptionColumnIndex),
                AmountColumn = ToColumn(AmountColumnIndex),
                DateOrder = (DateOrder)Math.Max(0, DateOrderIndex),
                DecimalSeparator = (DecimalSeparator)Math.Max(0, DecimalSeparatorIndex),
                ExpenseSign = (ExpenseSign)Math.Max(0, ExpenseSignIndex)
            };

        /// <summary>
        /// Displays a format and reads the file with it.
        /// </summary>
        private void ApplyFormat(CsvFormat format)
        {
            _isUpdating = true;

            _rows = CsvReader.Parse(_text, format.Delimiter);
            DelimiterIndex = Array.IndexOf(_delimiters, format.Delimiter);
            HeaderRow = format.HeaderRow;

            // The lists reset their selection when the columns are replaced, so select nothing before to always update them.
            DateColumnIndex = TimeColumnIndex = BeneficiaryColumnIndex = DescriptionColumnIndex = AmountColumnIndex = -1;
            Columns = GetColumnOptions(format.HeaderRow);

            DateColumnIndex = ToIndex(format.DateColumn);
            TimeColumnIndex = ToIndex(format.TimeColumn);
            BeneficiaryColumnIndex = ToIndex(format.BeneficiaryColumn);
            DescriptionColumnIndex = ToIndex(format.DescriptionColumn);
            AmountColumnIndex = ToIndex(format.AmountColumn);
            DisplayValueFormat(format);

            _isUpdating = false;
            ReadExpenses();
        }

        private void DisplayValueFormat(CsvFormat format)
        {
            DateOrderIndex = (int)format.DateOrder;
            DecimalSeparatorIndex = (int)format.DecimalSeparator;
            ExpenseSignIndex = (int)format.ExpenseSign;
        }

        private List<string> GetColumnOptions(int headerRow)
        {
            string[] names = GetColumnNames(headerRow);
            int count = _rows.Skip(headerRow).Select(row => row.Length).Append(names.Length).Max();

            List<string> options = [ResourceManager.GetString("CsvImportDialog/NoColumn")];

            for (int i = 0; i < count; i++)
            {
                string name = CsvReader.GetCell(names, i);
                options.Add(name.Length > 0
                    ? name
                    : string.Format(ResourceManager.GetString("CsvImportDialog/UnnamedColumn"), i + 1));
            }

            return options;
        }

        private void SelectWholeTimeFrame()
        {
            if (_result.Expenses.Count == 0)
                return;

            _isUpdating = true;
            StartDate = ToDateTime(_result.Expenses.Min(expense => expense.Date));
            EndDate = ToDateTime(_result.Expenses.Max(expense => expense.Date));
            _isUpdating = false;
        }

        private void ReadExpenses()
        {
            _result = ExpenseReader.Read(_rows, GetFormat());
            UpdateMonths();
            UpdateResult();
        }

        private void UpdateMonths()
        {
            List<DateOnly> months = [.. _result.Expenses.Select(GetMonth).Distinct().OrderDescending()];

            if (months.SequenceEqual(_availableMonths))
                return;

            DateOnly? selected = _availableMonths.Count > 0 && MonthIndex >= 0 ? _availableMonths[MonthIndex] : null;

            _isUpdating = true;
            _availableMonths = months;
            MonthIndex = -1;
            Months = months.ConvertAll(ExpenseDateFormatter.FormatMonth);
            MonthIndex = selected is DateOnly month && months.Contains(month) ? months.IndexOf(month) : months.Count > 0 ? 0 : -1;
            _isUpdating = false;
        }

        /// <summary>
        /// Selects the expenses to import and updates the preview.
        /// </summary>
        private void UpdateResult()
        {
            List<ImportedExpense> selected = [.. _result.Expenses.Where(IsInTimeFrame)];
            NewExpenses = DuplicateFilter.GetNew(selected, _existingExpenses);

            Preview = NewExpenses.Take(PREVIEW_COUNT).Select(expense => new CsvPreviewRow(expense)).ToList();
            CanImport = NewExpenses.Count > 0;

            Summary = string.Format(
                ResourceManager.GetString("CsvImportDialog/Summary"),
                NewExpenses.Count,
                AmountFormatter.Format(-NewExpenses.Sum(expense => expense.Amount)));

            (string Name, int Count)[] ignored =
            [
                ("ExistingRows", selected.Count - NewExpenses.Count),
                ("OtherTimeRows", _result.Expenses.Count - selected.Count),
                ("ReceivedRows", _result.ReceivedCount),
                ("InvalidRows", _result.InvalidCount)
            ];

            IgnoredRows = string.Join(Environment.NewLine, ignored
                .Where(reason => reason.Count > 0)
                .Select(reason => string.Format(ResourceManager.GetString($"CsvImportDialog/{reason.Name}"), reason.Count)));
        }

        private bool IsInTimeFrame(ImportedExpense expense)
            => (ImportPeriod)PeriodIndex switch
            {
                ImportPeriod.Month => MonthIndex >= 0 && GetMonth(expense) == _availableMonths[MonthIndex],
                ImportPeriod.Custom => !(expense.Date < ToDate(StartDate)) && !(expense.Date > ToDate(EndDate)),
                _ => true
            };

        /// <summary>
        /// Has to be called when a column was selected.
        /// </summary>
        /// <param name="index">The selected index, which is -1 while the columns are replaced.</param>
        /// <param name="containsValues">Whether the column contains dates or amounts, which can be written differently.</param>
        private void OnColumnSelected(int index, bool containsValues = false)
        {
            if (_isUpdating || index < 0)
                return;

            if (containsValues)
            {
                _isUpdating = true;
                DisplayValueFormat(CsvFormatDetector.DetectValues(_rows, GetFormat()));
                _isUpdating = false;
            }

            ReadExpenses();
        }

        private void OnValueFormatChanged()
        {
            if (!_isUpdating)
                ReadExpenses();
        }

        private void OnTimeFrameChanged()
        {
            if (!_isUpdating)
                UpdateResult();
        }

        partial void OnPeriodIndexChanged(int value) => OnTimeFrameChanged();

        partial void OnMonthIndexChanged(int value) => OnTimeFrameChanged();

        partial void OnStartDateChanged(DateTimeOffset? value) => OnTimeFrameChanged();

        partial void OnEndDateChanged(DateTimeOffset? value) => OnTimeFrameChanged();

        partial void OnDateColumnIndexChanged(int value) => OnColumnSelected(value, containsValues: true);

        partial void OnTimeColumnIndexChanged(int value) => OnColumnSelected(value);

        partial void OnBeneficiaryColumnIndexChanged(int value) => OnColumnSelected(value);

        partial void OnDescriptionColumnIndexChanged(int value) => OnColumnSelected(value);

        partial void OnAmountColumnIndexChanged(int value) => OnColumnSelected(value, containsValues: true);

        partial void OnDateOrderIndexChanged(int value) => OnValueFormatChanged();

        partial void OnDecimalSeparatorIndexChanged(int value) => OnValueFormatChanged();

        partial void OnExpenseSignIndexChanged(int value) => OnValueFormatChanged();

        partial void OnDelimiterIndexChanged(int value)
        {
            if (!_isUpdating && value >= 0)
                ApplyFormat(CsvFormatDetector.Detect(CsvReader.Parse(_text, _delimiters[value]), _delimiters[value]));
        }

        partial void OnHeaderRowChanged(double value)
        {
            if (!_isUpdating)
                ApplyFormat(CsvFormatDetector.DetectColumns(_rows, GetFormat()));
        }
    }
}
