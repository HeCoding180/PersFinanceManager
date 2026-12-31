using PersFinanceManager.Models;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.Formatting
{
    /// <summary>
    /// Formats how long it takes to reach the target of a saving.
    /// </summary>
    internal static class SavingTargetFormatter
    {
        /// <summary>
        /// Targets that take longer are not displayed with a date.
        /// </summary>
        private const int MAXIMUM_YEARS = 100;

        /// <summary>
        /// Formats the remaining time and the date, or the reason why there is none.
        /// </summary>
        public static string Format(Saving saving)
        {
            if (saving.TargetAmount <= 0)
                return GetString("TargetMissing");

            if (saving.SavedAmount >= saving.TargetAmount)
                return GetString("TargetReached");

            if (saving.Amount <= 0)
                return GetString("AmountMissing");

            DateOnly today = DateOnly.FromDateTime(DateTime.Today);

            return saving.GetTargetDate(today, MAXIMUM_YEARS) is DateOnly date
                ? $"{DateSpanFormatter.Format(DateSpan.Between(today, date))} ({date:d})"
                : string.Format(GetString("TargetTooFar"), DateSpanFormatter.FormatYears(MAXIMUM_YEARS));
        }

        private static string GetString(string name) => ResourceManager.GetString($"SavingEditor/{name}");
    }
}
