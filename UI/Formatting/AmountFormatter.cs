using PersFinanceManager.Configuration;

namespace PersFinanceManager.UI.Formatting
{
    /// <summary>
    /// Formats amounts using the currency selected in the settings and the regional format of Windows.
    /// </summary>
    internal static class AmountFormatter
    {
        private static int DecimalPlaces => ConfigManager.Config.Currency == Currency.JPY ? 0 : 2;

        /// <summary>
        /// Formats an amount, for example as "CHF 1,234.50".
        /// </summary>
        public static string Format(decimal amount) => Format(amount, DecimalPlaces);

        /// <summary>
        /// Formats an amount without decimal places, for example as "CHF 1,235".
        /// </summary>
        public static string FormatWhole(decimal amount) => Format(amount, 0);

        /// <summary>
        /// Rounds an amount to the precision it is displayed with.
        /// </summary>
        public static decimal Round(decimal amount)
            => decimal.Round(amount, DecimalPlaces, MidpointRounding.AwayFromZero);

        private static string Format(decimal amount, int decimalPlaces)
            => $"{ConfigManager.Config.Currency} {amount.ToString($"N{decimalPlaces}")}";
    }
}
