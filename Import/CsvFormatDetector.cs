using System.Globalization;

namespace PersFinanceManager.Import
{
    /// <summary>
    /// Guesses the format of a CSV file, as every bank uses a different one.
    /// </summary>
    internal static class CsvFormatDetector
    {
        //   ---   Private Constants   ---

        /// <summary>
        /// Number of rows at the start of the file that are searched for the column names.
        /// </summary>
        private const int MAXIMUM_HEADER_ROW = 50;

        /// <summary>
        /// Number of rows used to find out what the columns contain.
        /// </summary>
        private const int SAMPLE_COUNT = 500;

        /// <summary>
        /// Minimum share of values that have to be valid. Not all of them are, as there can be a total at the end.
        /// </summary>
        private const double MINIMUM_VALID_SHARE = 0.8;

        //   ---   Private Fields   ---

        private static readonly char[] _delimiters = [';', ',', '\t', '|'];

        // Parts of column names in the languages of Swiss banks and English. The best matches come first.

        private static readonly string[][] _dateNames =
        [
            ["transaction", "transaktion", "purchase", "einkauf", "kauf", "abschluss", "started"],
            ["booking", "buchung", "date", "datum", "data"]
        ];

        private static readonly string[] _otherDateNames = ["valuta", "value", "valeur"];

        private static readonly string[][] _amountNames =
        [
            ["debit", "belastung", "lastschrift", "débit", "addebit", "paid out", "money out", "withdraw", "ausgabe"],
            ["amount", "betrag", "montant", "importo"]
        ];

        private static readonly string[] _otherAmountNames =
        [
            "credit", "gutschrift", "crédit", "accredit", "paid in", "money in", "saldo", "balance", "solde", "guthaben",
            "number", "nummer", "numéro", "numero", "reference", "referenz", "iban", "konto", "account", "rate", "kurs", "fee"
        ];

        private static readonly string[][] _beneficiaryNames =
        [
            [
                "beneficiary", "payee", "recipient", "merchant", "empfänger", "begünstigt", "beguenstigt", "händler",
                "bénéficiaire", "destinataire", "commerçant", "beneficiario", "destinatario", "esercente"
            ],
            ["counterparty", "gegenpartei", "partner", "name", "nom", "nome"],
            ["description1", "beschreibung1"]
        ];

        private static readonly string[] _otherBeneficiaryNames =
            ["iban", "bic", "konto", "account", "compte", "conto", "reference", "referenz", "country", "category", "kategorie"];

        private static readonly string[][] _descriptionNames =
        [
            ["verwendungszweck", "purpose", "description", "beschreibung", "libellé", "descrizione", "motif", "causale"],
            ["buchungstext", "text", "details", "memo", "note", "mitteilung", "message", "communication", "reference"]
        ];

        //   ---   Public Methods   ---

        /// <summary>
        /// Guesses the complete format.
        /// </summary>
        public static CsvFormat Detect(string text)
        {
            CsvFormat? best = null;
            int bestColumnCount = -1;

            foreach (char delimiter in _delimiters)
            {
                CsvFormat format = Detect(CsvReader.Parse(text, delimiter), delimiter);
                int columnCount = new[]
                {
                    format.DateColumn, format.AmountColumn, format.BeneficiaryColumn, format.DescriptionColumn
                }.Count(column => column is not null);

                if (columnCount > bestColumnCount)
                    (best, bestColumnCount) = (format, columnCount);
            }

            return best!;
        }

        /// <summary>
        /// Guesses everything except the delimiter.
        /// </summary>
        public static CsvFormat Detect(IReadOnlyList<string[]> rows, char delimiter)
            => DetectColumns(rows, new CsvFormat { Delimiter = delimiter, HeaderRow = DetectHeaderRow(rows) });

        /// <summary>
        /// Guesses the columns and what they contain. The delimiter and the header row are not changed.
        /// </summary>
        public static CsvFormat DetectColumns(IReadOnlyList<string[]> rows, CsvFormat format)
        {
            List<string[]> samples = GetSamples(rows, format.HeaderRow);
            string[] names = format.HeaderRow > 0 ? rows.ElementAtOrDefault(format.HeaderRow - 1) ?? [] : [];
            List<int> columns = [.. Enumerable.Range(0, samples.Select(row => row.Length).DefaultIfEmpty(0).Max())];

            int? dateColumn = FindBest(
                columns.Where(column => IsMostly(samples, column, IsDate)), names, _dateNames, _otherDateNames);

            // Whole numbers are more likely to be something else, for example the number of the transaction.
            int? amountColumn = FindBest(
                columns.Where(column => column != dateColumn && IsMostly(samples, column, cell => IsAmount(cell) && !IsDate(cell)))
                    .OrderByDescending(column => samples.Exists(row => CsvReader.GetCell(row, column).AsSpan().ContainsAny('.', ','))),
                names, _amountNames, _otherAmountNames);

            int? timeColumn = columns
                .Where(column => IsMostly(samples, column, cell => DateParser.TryParseTime(cell, out _)))
                .Select(column => (int?)column)
                .FirstOrDefault();

            List<int> textColumns = [.. columns.Where(column
                => IsMostly(samples, column, cell => !IsDate(cell) && !IsAmount(cell) && !DateParser.TryParseTime(cell, out _)))];

            int? beneficiaryColumn = FindNamed(textColumns, names, _beneficiaryNames, _otherBeneficiaryNames);
            int? descriptionColumn = FindNamed(
                textColumns.Where(column => column != beneficiaryColumn), names, _descriptionNames, []);

            // Many files only have a single text that contains the beneficiary.
            if (beneficiaryColumn is null)
            {
                beneficiaryColumn = descriptionColumn ?? FindLongestText(samples, textColumns);
                descriptionColumn = FindNamed(
                    textColumns.Where(column => column != beneficiaryColumn), names, _descriptionNames, []);
            }

            return DetectValues(rows, format with
            {
                DateColumn = dateColumn,
                TimeColumn = timeColumn,
                BeneficiaryColumn = beneficiaryColumn,
                DescriptionColumn = descriptionColumn,
                AmountColumn = amountColumn
            });
        }

        /// <summary>
        /// Guesses how dates and amounts are written in the selected columns.
        /// </summary>
        public static CsvFormat DetectValues(IReadOnlyList<string[]> rows, CsvFormat format)
        {
            List<string[]> samples = GetSamples(rows, format.HeaderRow);
            List<string> dates = GetValues(samples, format.DateColumn);
            List<string> amounts = GetValues(samples, format.AmountColumn);

            // If the values can be read in more than one way, the regional settings decide, as those options come first.
            DateOrder dateOrder = GetDateOrders()
                .MaxBy(order => dates.Count(date => DateParser.TryParse(date, order, out _, out _)));

            DecimalSeparator separator = GetDecimalSeparators()
                .MaxBy(option => amounts.Count(amount => AmountParser.TryParse(amount, option, out _)));

            List<decimal> values = [.. amounts
                .Select(amount => AmountParser.TryParse(amount, separator, out decimal value) ? value : 0)
                .Where(value => value != 0)];

            return format with
            {
                DateOrder = dateOrder,
                DecimalSeparator = separator,
                ExpenseSign = values.Count(value => value < 0) * 2 >= values.Count ? ExpenseSign.Negative : ExpenseSign.Positive
            };
        }

        //   ---   Private Methods   ---

        /// <summary>
        /// Searches the first row that contains a date and an amount. The column names are in the row before it.
        /// </summary>
        private static int DetectHeaderRow(IReadOnlyList<string[]> rows)
        {
            int previousRow = 0;

            for (int i = 0; i < Math.Min(rows.Count, MAXIMUM_HEADER_ROW); i++)
            {
                if (rows[i].Any(IsDate) && rows[i].Any(cell => IsAmount(cell) && !IsDate(cell)))
                    return previousRow;

                if (rows[i].Count(cell => cell.Length > 0) > 1)
                    previousRow = i + 1;
            }

            return Math.Min(rows.Count, 1);
        }

        private static List<string[]> GetSamples(IReadOnlyList<string[]> rows, int headerRow)
            => [.. rows.Skip(headerRow).Where(row => !row.All(string.IsNullOrEmpty)).Take(SAMPLE_COUNT)];

        private static List<string> GetValues(List<string[]> rows, int? column)
            => [.. rows.Select(row => CsvReader.GetCell(row, column)).Where(cell => cell.Length > 0)];

        private static bool IsMostly(List<string[]> samples, int column, Func<string, bool> isValid)
        {
            List<string> values = GetValues(samples, column);
            return values.Count > 0 && values.Count(isValid) >= values.Count * MINIMUM_VALID_SHARE;
        }

        private static bool IsDate(string cell)
            => Enum.GetValues<DateOrder>().Any(order => DateParser.TryParse(cell, order, out _, out _));

        private static bool IsAmount(string cell)
            => Enum.GetValues<DecimalSeparator>().Any(separator => AmountParser.TryParse(cell, separator, out _));

        /// <summary>
        /// Gets the column with the best name, even if none of the names match.
        /// </summary>
        private static int? FindBest(IEnumerable<int> columns, string[] names, string[][] goodNames, string[] badNames)
        {
            List<int> candidates = [.. columns];

            return FindNamed(candidates, names, goodNames, badNames)
                ?? FindNamed(candidates, names, goodNames, [])
                ?? candidates.Where(column => !ContainsAny(names, column, badNames)).Select(column => (int?)column).FirstOrDefault()
                ?? candidates.Select(column => (int?)column).FirstOrDefault();
        }

        private static int? FindNamed(IEnumerable<int> columns, string[] names, string[][] goodNames, string[] badNames)
        {
            List<int> candidates = [.. columns.Where(column => !ContainsAny(names, column, badNames))];

            return goodNames
                .Select(group => candidates
                    .Where(column => ContainsAny(names, column, group))
                    .Select(column => (int?)column)
                    .FirstOrDefault())
                .FirstOrDefault(column => column is not null);
        }

        private static bool ContainsAny(string[] names, int column, string[] parts)
        {
            string name = CsvReader.GetCell(names, column);
            return parts.Any(part => name.Contains(part, StringComparison.OrdinalIgnoreCase));
        }

        private static int? FindLongestText(List<string[]> samples, List<int> columns)
            => columns.Count == 0
                ? null
                : columns.MaxBy(column => samples.Sum(row => CsvReader.GetCell(row, column).Length));

        private static DateOrder[] GetDateOrders()
            => CultureInfo.CurrentCulture.DateTimeFormat.ShortDatePattern.StartsWith('M')
                ? [DateOrder.MonthDayYear, DateOrder.DayMonthYear, DateOrder.YearMonthDay]
                : [DateOrder.DayMonthYear, DateOrder.MonthDayYear, DateOrder.YearMonthDay];

        private static DecimalSeparator[] GetDecimalSeparators()
            => CultureInfo.CurrentCulture.NumberFormat.NumberDecimalSeparator == ","
                ? [DecimalSeparator.Comma, DecimalSeparator.Point]
                : [DecimalSeparator.Point, DecimalSeparator.Comma];
    }
}
