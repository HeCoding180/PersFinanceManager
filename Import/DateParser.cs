using System.Globalization;
using System.Text.RegularExpressions;

namespace PersFinanceManager.Import
{
    /// <summary>
    /// Reads dates and times in the formats used by banks.
    /// </summary>
    internal static partial class DateParser
    {
        private const int MINIMUM_YEAR = 1900;

        private static readonly string[] _dayMonthYearFormats = ["d M yyyy", "d M yy", "d MMM yyyy", "d MMM yy", "d MMMM yyyy"];
        private static readonly string[] _monthDayYearFormats = ["M d yyyy", "M d yy", "MMM d yyyy", "MMM d yy", "MMMM d yyyy"];
        private static readonly string[] _yearMonthDayFormats = ["yyyy M d", "yyyy MMM d", "yyyyMMdd"];

        /// <summary>
        /// Reads a date that may be followed by a time. A time zone is ignored.
        /// </summary>
        /// <param name="text">The text to read.</param>
        /// <param name="order">The order of the parts of the date.</param>
        /// <param name="date">The date.</param>
        /// <param name="time">The time, or <see langword="null"/> if the text doesn't contain one.</param>
        /// <returns><see langword="true"/> if the text contains a valid date.</returns>
        public static bool TryParse(string text, DateOrder order, out DateOnly date, out TimeOnly? time)
        {
            date = default;
            time = null;

            Match match = DateTimeRegex().Match(text);

            if (!match.Success)
                return false;

            if (match.Groups["time"].Success)
            {
                if (!TryParseTime(match.Groups["time"].Value, out TimeOnly parsedTime))
                    return false;

                time = parsedTime;
            }

            string[] formats = order switch
            {
                DateOrder.DayMonthYear => _dayMonthYearFormats,
                DateOrder.MonthDayYear => _monthDayYearFormats,
                DateOrder.YearMonthDay => _yearMonthDayFormats,
                _ => throw new ArgumentOutOfRangeException(nameof(order), order, null)
            };

            string parts = SeparatorRegex().Replace(match.Groups["date"].Value, " ").Trim();

            return (TryParseExact(parts, formats, CultureInfo.InvariantCulture, out date)
                    || TryParseExact(parts, formats, CultureInfo.CurrentCulture, out date))
                && date.Year >= MINIMUM_YEAR;
        }

        /// <summary>
        /// Reads a time without a date.
        /// </summary>
        public static bool TryParseTime(string text, out TimeOnly time)
        {
            time = default;
            return text.Contains(':') && TimeOnly.TryParse(text, CultureInfo.InvariantCulture, out time);
        }

        private static bool TryParseExact(string text, string[] formats, CultureInfo culture, out DateOnly date)
            => DateOnly.TryParseExact(text, formats, culture, DateTimeStyles.None, out date);

        [GeneratedRegex(@"^(?<date>.+?)(?:(?:T|,?\s+)(?<time>\d{1,2}:\d{2}(?::\d{2}(?:\.\d{1,7})?)?(?:\s*[AP]M)?)\s*(?:Z|[+-]\d{2}:?\d{2})?)?$",
            RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
        private static partial Regex DateTimeRegex();

        [GeneratedRegex(@"[\s./,-]+")]
        private static partial Regex SeparatorRegex();
    }
}
