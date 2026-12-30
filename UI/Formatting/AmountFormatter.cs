using PersFinanceManager.Configuration;

namespace PersFinanceManager.UI.Formatting
{
    /// <summary>
    /// Formats amounts using the currency selected in the settings and the regional format of Windows.
    /// </summary>
    internal static class AmountFormatter
    {
        /// <summary>
        /// Formats an amount, for example as "CHF 1,234.50".
        /// </summary>
        public static string Format(decimal amount)
        {
            Currency currency = ConfigManager.Config.Currency;
            string format = currency == Currency.JPY ? "N0" : "N2";
            return $"{currency} {amount.ToString(format)}";
        }
    }
}
