using PersFinanceManager.Models;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.Formatting
{
    /// <summary>
    /// Formats how often something is paid.
    /// </summary>
    internal static class PeriodFormatter
    {
        /// <summary>
        /// Formats the time period of an item, for example as "Monthly" or "Every 6 Weeks".
        /// </summary>
        public static string Format(RecurringItem item)
            => item.PeriodCount == 1
                ? ResourceManager.GetString(item.PeriodUnit switch
                {
                    TimeUnit.Day => "RecurringAmountEditor/DailyItem/Content",
                    TimeUnit.Week => "RecurringAmountEditor/WeeklyItem/Content",
                    TimeUnit.Month => "RecurringAmountEditor/MonthlyItem/Content",
                    TimeUnit.Year => "RecurringAmountEditor/YearlyItem/Content",
                    _ => throw new InvalidOperationException($"Unknown time unit: {item.PeriodUnit}")
                })
                : string.Format(
                    ResourceManager.GetGenericString("EveryPeriod"),
                    item.PeriodCount,
                    ResourceManager.GetWordString(item.PeriodUnit.ToString(), item.PeriodCount));
    }
}
