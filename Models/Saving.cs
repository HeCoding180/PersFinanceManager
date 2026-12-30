namespace PersFinanceManager.Models
{
    /// <summary>
    /// An amount that is saved regularly. The balance is the one of the saving, so it is positive.
    /// </summary>
    public sealed class Saving : RecurringItem
    {
        public SavingType Type { get; init; } = SavingType.Target;

        /// <summary>
        /// Gets the amount that is saved already.
        /// </summary>
        public decimal SavedAmount { get; init; }

        /// <summary>
        /// Gets the amount to reach. Only used for <see cref="SavingType.Target"/>.
        /// </summary>
        public decimal TargetAmount { get; init; }

        /// <summary>
        /// Gets the number of years the progression is displayed for. Only used for <see cref="SavingType.Endless"/>.
        /// </summary>
        public int ProjectionYears { get; init; } = 10;

        /// <summary>
        /// Calculates when <see cref="TargetAmount"/> is reached. The first amount is saved one period from today.
        /// </summary>
        /// <param name="today">The current date.</param>
        /// <param name="maximumYears">Number of years after which the calculation is stopped.</param>
        /// <returns>
        /// The date, which is <paramref name="today"/> if the target is already reached,
        /// or <see langword="null"/> if it is not reached within <paramref name="maximumYears"/>.
        /// </returns>
        public DateOnly? GetTargetDate(DateOnly today, int maximumYears)
        {
            decimal missingAmount = TargetAmount - SavedAmount;

            if (missingAmount <= 0)
                return today;

            // Check the approximate duration first, as the exact number of periods could be too large for a date.
            if (GetYearlyBalance() * (maximumYears + 1) < missingAmount)
                return null;

            int periods = (int)Math.Ceiling(missingAmount / Amount);
            DateOnly date = PeriodUnit.AddTo(today, periods * PeriodCount);

            return date <= today.AddYears(maximumYears) ? date : null;
        }

        /// <summary>
        /// Calculates the saved amount from today until the end of <see cref="ProjectionYears"/>, without any interest.
        /// </summary>
        /// <param name="stepCount">Number of steps of equal length. <see cref="ProjectionYears"/> has to be a multiple of it.</param>
        public IReadOnlyList<SavingProgress> GetProgression(int stepCount)
            => Enumerable.Range(0, stepCount + 1)
                .Select(step => step * ProjectionYears / stepCount)
                .Select(years => new SavingProgress(years, SavedAmount + GetYearlyBalance() * years))
                .ToList();

        protected override decimal GetBalancePerPeriod() => Amount;
    }
}
