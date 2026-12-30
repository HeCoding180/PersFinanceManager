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
    }
}
