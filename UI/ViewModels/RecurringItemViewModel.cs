using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Configuration;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// Base class for the view model of a single recurring income or expense.
    /// </summary>
    /// <remarks>
    /// Derived classes have to call <see cref="CompleteInitialization"/> once all of their values are set.
    /// </remarks>
    public abstract partial class RecurringItemViewModel : ObservableObject
    {
        public const double MAXIMUM_AMOUNT = 1_000_000_000_000;
        public const double MAXIMUM_PERIOD_COUNT = 1000;

        /// <summary>
        /// Index of the custom period in the list of periods. The entries before it match the <see cref="TimeUnit"/> enum.
        /// </summary>
        private const int CUSTOM_PERIOD_INDEX = 4;

        private readonly RecurringItemsViewModel _owner;
        private bool _isInitialized;

        protected RecurringItemViewModel(RecurringItem item, RecurringItemsViewModel owner, IDialogService dialogs)
        {
            _owner = owner;
            Dialogs = dialogs;

            Id = item.Id;
            ColorIndex = item.ColorIndex;
            SortOrder = item.SortOrder;
            TimeUnits = Enum.GetValues<TimeUnit>().Select(unit => new TimeUnitOption(unit, item.PeriodCount)).ToList();

            Name = item.Name;
            Amount = (double)item.Amount;
            PeriodCount = item.PeriodCount;
            TimeUnitIndex = (int)item.PeriodUnit;
            PeriodIndex = item.PeriodCount == 1 ? (int)item.PeriodUnit : CUSTOM_PERIOD_INDEX;
        }

        //   ---   Events   ---

        /// <summary>
        /// Raised when the user changed a value that has to be saved.
        /// </summary>
        public event EventHandler? Changed;

        //   ---   Properties   ---

        public Guid Id { get; }

        /// <summary>
        /// Gets or sets the index of the displayed color. Set by the list if it depends on the size of the item.
        /// </summary>
        [ObservableProperty]
        public partial int ColorIndex { get; set; }

        /// <summary>
        /// Gets whether the user can change the position in the list.
        /// </summary>
        public virtual bool IsMovable => true;

        /// <summary>
        /// Gets or sets the position in the list. Set by the list, which also saves it.
        /// </summary>
        public int SortOrder { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasName))]
        public partial string Name { get; set; }

        public bool HasName => !string.IsNullOrWhiteSpace(Name);

        public string AmountHeader { get; } = string.Format(
            ResourceManager.GetString("RecurringAmountEditor/AmountHeader"), ConfigManager.Config.Currency);

        /// <summary>
        /// Gets or sets the amount per period. This is <see cref="double.NaN"/> while the number box is empty.
        /// </summary>
        [ObservableProperty]
        public partial double Amount { get; set; }

        /// <summary>
        /// Gets or sets the selected period: a <see cref="TimeUnit"/> or the custom period.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsCustomPeriod))]
        public partial int PeriodIndex { get; set; }

        public bool IsCustomPeriod => PeriodIndex == CUSTOM_PERIOD_INDEX;

        /// <summary>
        /// Gets or sets the number of time units of a custom period.
        /// This is <see cref="double.NaN"/> while the number box is empty.
        /// </summary>
        [ObservableProperty]
        public partial double PeriodCount { get; set; }

        /// <summary>
        /// Gets or sets the selected entry of <see cref="TimeUnits"/> of a custom period.
        /// </summary>
        [ObservableProperty]
        public partial int TimeUnitIndex { get; set; }

        /// <summary>
        /// Gets the units for a custom period, in the same order as the <see cref="TimeUnit"/> enum.
        /// </summary>
        public IReadOnlyList<TimeUnitOption> TimeUnits { get; }

        /// <summary>
        /// Gets by how much the item changes the balance per month.
        /// </summary>
        public string MonthlyBalance
            => AmountFormatter.Format(ToModel().GetYearlyBalance() / TimeUnitExtensions.MONTHS_PER_YEAR);

        /// <summary>
        /// Gets by how much the item changes the balance per year.
        /// </summary>
        public string YearlyBalance => AmountFormatter.Format(ToModel().GetYearlyBalance());

        protected IDialogService Dialogs { get; }

        /// <summary>
        /// Gets the length of a period in <see cref="SelectedPeriodUnit"/>.
        /// </summary>
        protected int SelectedPeriodCount => IsCustomPeriod ? GetCustomPeriodCount() : 1;

        protected TimeUnit SelectedPeriodUnit => (TimeUnit)(IsCustomPeriod ? TimeUnitIndex : PeriodIndex);

        //   ---   Public Methods   ---

        /// <summary>
        /// Converts the value of a number box, which is <see cref="double.NaN"/> while it is empty.
        /// </summary>
        public static decimal ToAmount(double value) => double.IsNaN(value) ? 0m : (decimal)value;

        public abstract RecurringItem ToModel();

        /// <summary>
        /// Updates which directions the item can be moved to.
        /// </summary>
        public void NotifyPositionChanged()
        {
            MoveUpCommand.NotifyCanExecuteChanged();
            MoveDownCommand.NotifyCanExecuteChanged();
        }

        //   ---   Commands   ---

        [RelayCommand]
        private async Task RenameAsync()
        {
            if (await Dialogs.RenameAsync(Name) is string name)
                Name = name;
        }

        [RelayCommand(CanExecute = nameof(CanMoveUp))]
        private Task MoveUpAsync() => _owner.MoveAsync(this, -1);

        private bool CanMoveUp() => _owner.CanMove(this, -1);

        [RelayCommand(CanExecute = nameof(CanMoveDown))]
        private Task MoveDownAsync() => _owner.MoveAsync(this, 1);

        private bool CanMoveDown() => _owner.CanMove(this, 1);

        [RelayCommand]
        private async Task DeleteAsync()
        {
            if (await ConfirmDeleteAsync())
                await _owner.DeleteAsync(this);
        }

        //   ---   Protected Methods   ---

        /// <summary>
        /// Asks the user whether the item should be deleted.
        /// </summary>
        protected abstract Task<bool> ConfirmDeleteAsync();

        /// <summary>
        /// Changes are only reported after this method was called.
        /// </summary>
        protected void CompleteInitialization() => _isInitialized = true;

        /// <summary>
        /// Has to be called when a value that has to be saved was changed.
        /// </summary>
        protected void NotifyChanged()
        {
            // The values are still being set by the constructor before.
            if (!_isInitialized)
                return;

            UpdateCalculatedValues();
            Changed?.Invoke(this, EventArgs.Empty);
        }

        /// <summary>
        /// Updates the values that are calculated from the entered ones.
        /// </summary>
        protected virtual void UpdateCalculatedValues()
        {
            OnPropertyChanged(nameof(MonthlyBalance));
            OnPropertyChanged(nameof(YearlyBalance));
        }

        //   ---   Private Methods   ---

        private int GetCustomPeriodCount()
            => double.IsNaN(PeriodCount) ? 1 : Math.Max(1, (int)Math.Round(PeriodCount, MidpointRounding.AwayFromZero));

        partial void OnNameChanged(string value) => NotifyChanged();

        partial void OnAmountChanged(double value) => NotifyChanged();

        partial void OnPeriodIndexChanged(int oldValue, int newValue)
        {
            // Start with the period that was selected before, so only the changed values have to be entered.
            if (_isInitialized && newValue == CUSTOM_PERIOD_INDEX)
            {
                TimeUnitIndex = oldValue;
                PeriodCount = 1;
            }

            NotifyChanged();
        }

        partial void OnPeriodCountChanged(double value)
        {
            foreach (TimeUnitOption unit in TimeUnits)
                unit.UpdateText(GetCustomPeriodCount());

            NotifyChanged();
        }

        partial void OnTimeUnitIndexChanged(int value) => NotifyChanged();
    }
}
