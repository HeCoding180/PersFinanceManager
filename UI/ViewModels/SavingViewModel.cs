using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Configuration;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a single saving.
    /// </summary>
    public sealed partial class SavingViewModel : RecurringItemViewModel
    {
        private const int PROJECTION_YEARS_STEP = 5;
        private const int MAXIMUM_PROJECTION_YEARS = 50;
        private const int PROGRESSION_STEP_COUNT = 5;

        /// <summary>
        /// Targets that take longer are not displayed with a date.
        /// </summary>
        private const int MAXIMUM_TARGET_YEARS = 100;

        private readonly SavingsViewModel _owner;

        /// <param name="saving">The displayed saving.</param>
        /// <param name="links">The links to payments.</param>
        /// <param name="owner">The list of savings.</param>
        /// <param name="dialogs">Asks the user for input.</param>
        public SavingViewModel(Saving saving, PaymentLinksViewModel links, SavingsViewModel owner, IDialogService dialogs)
            : base(saving, owner, dialogs)
        {
            _owner = owner;
            Links = links;

            TypeIndex = (int)saving.Type;
            SavedAmount = (double)saving.SavedAmount;
            TargetAmount = (double)saving.TargetAmount;
            ProjectionYearsIndex = saving.ProjectionYears / PROJECTION_YEARS_STEP - 1;

            CompleteInitialization();
            UpdateLeftover();
        }

        //   ---   Properties   ---

        /// <summary>
        /// Gets or sets the selected <see cref="SavingType"/>.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsTarget))]
        [NotifyPropertyChangedFor(nameof(IsEndless))]
        public partial int TypeIndex { get; set; }

        public bool IsTarget => TypeIndex == (int)SavingType.Target;

        public bool IsEndless => TypeIndex == (int)SavingType.Endless;

        public string SavedAmountHeader { get; } = FormatHeader("SavedAmountHeader");

        /// <summary>
        /// Gets or sets the amount that is saved already. This is <see cref="double.NaN"/> while the number box is empty.
        /// </summary>
        [ObservableProperty]
        public partial double SavedAmount { get; set; }

        public string TargetAmountHeader { get; } = FormatHeader("TargetAmountHeader");

        /// <summary>
        /// Gets or sets the amount to reach. This is <see cref="double.NaN"/> while the number box is empty.
        /// </summary>
        [ObservableProperty]
        public partial double TargetAmount { get; set; }

        /// <summary>
        /// Gets the time frames the progression can be displayed for.
        /// </summary>
        public IReadOnlyList<string> ProjectionYearsOptions { get; } = Enumerable
            .Range(1, MAXIMUM_PROJECTION_YEARS / PROJECTION_YEARS_STEP)
            .Select(index => DateSpanFormatter.FormatYears(index * PROJECTION_YEARS_STEP))
            .ToList();

        /// <summary>
        /// Gets or sets the selected entry of <see cref="ProjectionYearsOptions"/>.
        /// </summary>
        [ObservableProperty]
        public partial int ProjectionYearsIndex { get; set; }

        /// <summary>
        /// Gets how much money per time period is not used for anything else.
        /// </summary>
        [ObservableProperty]
        public partial string Leftover { get; private set; } = "";

        [ObservableProperty]
        public partial bool IsLeftoverNegative { get; private set; }

        /// <summary>
        /// Gets how long it takes to reach the target.
        /// </summary>
        public string TargetText
        {
            get
            {
                Saving saving = ToModel();

                if (saving.TargetAmount <= 0)
                    return GetString("TargetMissing");

                if (saving.SavedAmount >= saving.TargetAmount)
                    return GetString("TargetReached");

                if (saving.Amount <= 0)
                    return GetString("AmountMissing");

                DateOnly today = DateOnly.FromDateTime(DateTime.Today);

                return saving.GetTargetDate(today, MAXIMUM_TARGET_YEARS) is DateOnly date
                    ? $"{DateSpanFormatter.Format(DateSpan.Between(today, date))} ({date:d})"
                    : string.Format(GetString("TargetTooFar"), DateSpanFormatter.FormatYears(MAXIMUM_TARGET_YEARS));
            }
        }

        /// <summary>
        /// Gets the saved amount over the selected time frame.
        /// </summary>
        public IReadOnlyList<SavingProgress> Progression => ToModel().GetProgression(PROGRESSION_STEP_COUNT);

        /// <summary>
        /// Gets the links to payments that are not displayed as variable expenses.
        /// </summary>
        public PaymentLinksViewModel Links { get; }

        //   ---   Public Methods   ---

        public override Saving ToModel()
            => new()
            {
                Id = Id,
                Name = Name.Trim(),
                Amount = ToAmount(Amount),
                PeriodCount = SelectedPeriodCount,
                PeriodUnit = SelectedPeriodUnit,
                ColorIndex = ColorIndex,
                SortOrder = SortOrder,
                Type = (SavingType)TypeIndex,
                SavedAmount = ToAmount(SavedAmount),
                TargetAmount = ToAmount(TargetAmount),
                ProjectionYears = (ProjectionYearsIndex + 1) * PROJECTION_YEARS_STEP
            };

        /// <summary>
        /// Has to be called when the money used for something else was changed.
        /// </summary>
        public void UpdateLeftover()
        {
            // Round first, as very small negative amounts would be displayed as a negative zero otherwise.
            decimal periodsPerYear = SelectedPeriodUnit.GetCountPerYear() / SelectedPeriodCount;
            decimal leftover = AmountFormatter.Round(_owner.GetYearlyLeftover(this) / periodsPerYear);

            Leftover = AmountFormatter.Format(leftover);
            IsLeftoverNegative = leftover < 0;
        }

        //   ---   Protected Methods   ---

        protected override Task<bool> ConfirmDeleteAsync() => Dialogs.ConfirmDeleteSavingAsync(Name);

        protected override void UpdateCalculatedValues()
        {
            base.UpdateCalculatedValues();
            UpdateLeftover();
            OnPropertyChanged(nameof(TargetText));
            OnPropertyChanged(nameof(Progression));
        }

        //   ---   Private Methods   ---

        private static string GetString(string name) => ResourceManager.GetString($"SavingEditor/{name}");

        private static string FormatHeader(string name) => string.Format(GetString(name), ConfigManager.Config.Currency);

        partial void OnTypeIndexChanged(int value) => NotifyChanged();

        partial void OnSavedAmountChanged(double value) => NotifyChanged();

        partial void OnTargetAmountChanged(double value) => NotifyChanged();

        partial void OnProjectionYearsIndexChanged(int value) => NotifyChanged();
    }
}
