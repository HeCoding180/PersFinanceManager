namespace PersFinanceManager.Models
{
    /// <summary>
    /// Time between two dates, split into calendar units.
    /// </summary>
    public sealed record DateSpan(int Years, int Months, int Days)
    {
        /// <summary>
        /// Calculates the time between two dates.
        /// </summary>
        /// <param name="start">The first date.</param>
        /// <param name="end">The second date. Must not be before <paramref name="start"/>.</param>
        public static DateSpan Between(DateOnly start, DateOnly end)
        {
            int months = TimeUnit.Month.CountBetween(start, end);

            if (start.AddMonths(months) > end)
                months--;

            int monthsPerYear = (int)TimeUnitExtensions.MONTHS_PER_YEAR;
            return new DateSpan(months / monthsPerYear, months % monthsPerYear, end.DayNumber - start.AddMonths(months).DayNumber);
        }
    }
}
