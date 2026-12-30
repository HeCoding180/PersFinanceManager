using System.Globalization;
using System.Text.RegularExpressions;

namespace PersFinanceManager.Import
{
    /// <summary>
    /// Reads amounts in the formats used by banks, for example "-1'234.50", "1.234,50-" or "CHF 12.50".
    /// </summary>
    internal static partial class AmountParser
    {
        /// <summary>
        /// Longer numbers are references or account numbers.
        /// </summary>
        private const decimal MAXIMUM_AMOUNT = 1_000_000_000_000;

        /// <param name="text">The text to read.</param>
        /// <param name="separator">The character that separates the decimal places.</param>
        /// <param name="amount">The amount.</param>
        /// <returns><see langword="true"/> if the text is a valid amount.</returns>
        public static bool TryParse(string text, DecimalSeparator separator, out decimal amount)
        {
            amount = 0;

            Match match = AmountRegex().Match(IgnoredRegex().Replace(text, ""));

            if (!match.Success)
                return false;

            string number = match.Groups["number"].Value;

            // Groups of thousands have to be complete, so dates and numbers with the other separator are not accepted.
            if (!(separator == DecimalSeparator.Point ? PointRegex() : CommaRegex()).IsMatch(number))
                return false;

            number = separator == DecimalSeparator.Point
                ? number.Replace(",", "")
                : number.Replace(".", "").Replace(',', '.');

            if (!decimal.TryParse(number, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out amount)
                || amount > MAXIMUM_AMOUNT)
            {
                return false;
            }

            // In "12.-", the dash replaces the decimal places.
            bool hasTrailingMinus = match.Groups["trailing"].Success && !number.EndsWith('.');

            if (match.Groups["minus"].Success || match.Groups["bracket"].Success || hasTrailingMinus)
                amount = -amount;

            return true;
        }

        /// <remarks>
        /// Allows a currency and a sign on both sides. Brackets are used for negative amounts in accounting.
        /// </remarks>
        [GeneratedRegex(@"^(?<bracket>\()?(?:(?<minus>[-\u2212\u2013])|\+)?(?:[\p{L}\p{Sc}]{1,3}\.?)?(?:(?<minus>[-\u2212\u2013])|\+)?"
            + @"(?<number>[\d.,]*\d[\d.,]*)(?:(?<trailing>[-\u2212\u2013])|\+)?[\p{L}\p{Sc}]{0,3}\)?$")]
        private static partial Regex AmountRegex();

        /// <summary>
        /// Spaces and apostrophes, which are only used to separate thousands.
        /// </summary>
        [GeneratedRegex(@"[\s'\u2019]")]
        private static partial Regex IgnoredRegex();

        [GeneratedRegex(@"^(?:\d*|\d{1,3}(?:,\d{3})+)(?:\.\d*)?$")]
        private static partial Regex PointRegex();

        [GeneratedRegex(@"^(?:\d*|\d{1,3}(?:\.\d{3})+)(?:,\d*)?$")]
        private static partial Regex CommaRegex();
    }
}
