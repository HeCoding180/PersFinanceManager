using PersFinanceManager.Models;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.Formatting
{
    /// <summary>
    /// Formats the time between two dates.
    /// </summary>
    internal static class DateSpanFormatter
    {
        /// <summary>
        /// Formats a time span using its largest unit and the one below it, for example as "2 Years, 3 Months".
        /// </summary>
        public static string Format(DateSpan span)
        {
            (string Word, int Count)[] units = [("Year", span.Years), ("Month", span.Months), ("Day", span.Days)];

            return string.Join(", ", units
                .SkipWhile(unit => unit.Count == 0)
                .Take(2)
                .Where(unit => unit.Count > 0)
                .Select(unit => FormatCount(unit.Word, unit.Count)));
        }

        /// <summary>
        /// Formats a number of years, for example as "5 Years".
        /// </summary>
        public static string FormatYears(int count) => FormatCount("Year", count);

        private static string FormatCount(string word, int count) => $"{count} {ResourceManager.GetWordString(word, count)}";
    }
}
