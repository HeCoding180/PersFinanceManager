namespace PersFinanceManager.Models
{
    /// <summary>
    /// Calculations with <see cref="TimeUnit"/>.
    /// </summary>
    public static class TimeUnitExtensions
    {
        private const decimal DAYS_PER_YEAR = 365m;
        private const decimal DAYS_PER_WEEK = 7m;
        public const decimal MONTHS_PER_YEAR = 12m;

        /// <summary>
        /// Gets how many times the unit fits into a year. Leap years are ignored.
        /// </summary>
        public static decimal GetCountPerYear(this TimeUnit unit)
            => unit switch
            {
                TimeUnit.Day => DAYS_PER_YEAR,
                TimeUnit.Week => DAYS_PER_YEAR / DAYS_PER_WEEK,
                TimeUnit.Month => MONTHS_PER_YEAR,
                TimeUnit.Year => 1m,
                _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null)
            };

        /// <summary>
        /// Adds a number of units to a date. If the resulting month is too short, its last day is used.
        /// </summary>
        public static DateOnly AddTo(this TimeUnit unit, DateOnly date, int count)
            => unit switch
            {
                TimeUnit.Day => date.AddDays(count),
                TimeUnit.Week => date.AddDays(count * (int)DAYS_PER_WEEK),
                TimeUnit.Month => date.AddMonths(count),
                TimeUnit.Year => date.AddYears(count),
                _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null)
            };

        /// <summary>
        /// Counts how many times the unit fits between two dates. For months and years, the days are ignored,
        /// so the result can be one too high.
        /// </summary>
        public static int CountBetween(this TimeUnit unit, DateOnly start, DateOnly end)
            => unit switch
            {
                TimeUnit.Day => end.DayNumber - start.DayNumber,
                TimeUnit.Week => (end.DayNumber - start.DayNumber) / (int)DAYS_PER_WEEK,
                TimeUnit.Month => (end.Year - start.Year) * (int)MONTHS_PER_YEAR + end.Month - start.Month,
                TimeUnit.Year => end.Year - start.Year,
                _ => throw new ArgumentOutOfRangeException(nameof(unit), unit, null)
            };
    }
}
