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
        public static string Format(decimal amount)
            => $"{ConfigManager.Config.Currency} {amount.ToString($"N{DecimalPlaces}")}";

        /// <summary>
        /// Formats an amount without currency and decimal places, for example as "1,235". Used where space is limited.
        /// </summary>
        public static string FormatWhole(decimal amount) => amount.ToString("N0");

        /// <summary>
        /// Rounds an amount to the precision it is displayed with.
        /// </summary>
        public static decimal Round(decimal amount)
            => decimal.Round(amount, DecimalPlaces, MidpointRounding.AwayFromZero);
    }
}
