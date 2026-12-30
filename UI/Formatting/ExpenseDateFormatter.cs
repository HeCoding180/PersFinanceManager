namespace PersFinanceManager.UI.Formatting
{
    /// <summary>
    /// Formats dates using the regional format of Windows.
    /// </summary>
    internal static class ExpenseDateFormatter
    {
        /// <summary>
        /// Formats a date, followed by the time if it is known.
        /// </summary>
        public static string Format(DateOnly date, TimeOnly? time)
            => time is TimeOnly knownTime ? $"{date:d} {knownTime:t}" : date.ToString("d");

        /// <summary>
        /// Formats a month, for example as "December 2026".
        /// </summary>
        public static string FormatMonth(DateOnly month) => month.ToString("Y");
    }
}
