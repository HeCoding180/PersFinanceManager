using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Configuration;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.Formatting;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a single income stream.
    /// </summary>
    public sealed partial class IncomeStreamViewModel : ObservableObject
    {
        public const double MAXIMUM_AMOUNT = 1_000_000_000_000;
        public const double MAXIMUM_PERIOD_COUNT = 1000;

        /// <summary>
        /// Index of the custom period in the list of periods. The entries before it match the <see cref="TimeUnit"/> enum.
        /// </summary>
        private const int CUSTOM_PERIOD_INDEX = 4;

        private readonly IncomeStreamsViewModel _owner;
        private readonly IDialogService _dialogs;
        private readonly bool _isInitialized;

        public IncomeStreamViewModel(IncomeStream stream, IncomeStreamsViewModel owner, IDialogService dialogs)
        {
            _owner = owner;
            _dialogs = dialogs;

            Id = stream.Id;
            ColorIndex = stream.ColorIndex;
            SortOrder = stream.SortOrder;
            TimeUnits = Enum.GetValues<TimeUnit>().Select(unit => new TimeUnitOption(unit, stream.PeriodCount)).ToList();

            Name = stream.Name;
            Amount = (double)stream.Amount;
            PeriodCount = stream.PeriodCount;
            TimeUnitIndex = (int)stream.PeriodUnit;
            PeriodIndex = stream.PeriodCount == 1 ? (int)stream.PeriodUnit : CUSTOM_PERIOD_INDEX;

            foreach (IncomeDeduction deduction in stream.Deductions)
                AddDeduction(new DeductionViewModel(deduction, this, dialogs));

            _isInitialized = true;
        }

        //   ---   Events   ---

        /// <summary>
        /// Raised when the user changed a value that has to be saved, including the deductions.
        /// </summary>
        public event EventHandler? Changed;

        //   ---   Properties   ---

        public Guid Id { get; }

        public int ColorIndex { get; }

        /// <summary>
        /// Gets or sets the position in the list. Set by the list, which also saves it.
        /// </summary>
        public int SortOrder { get; set; }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasName))]
        public partial string Name { get; set; }

        public bool HasName => !string.IsNullOrWhiteSpace(Name);

        public string AmountHeader { get; } = string.Format(
            ResourceManager.GetString("IncomeStreamEditor/AmountHeader"), ConfigManager.Config.Currency);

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

        public ObservableCollection<DeductionViewModel> Deductions { get; } = [];

        /// <summary>
        /// Gets the monthly income after deductions.
        /// </summary>
        public string MonthlyIncome
            => AmountFormatter.Format(ToModel().GetYearlyNet() / TimeUnitExtensions.MONTHS_PER_YEAR);

        /// <summary>
        /// Gets the yearly income after deductions.
        /// </summary>
        public string YearlyIncome => AmountFormatter.Format(ToModel().GetYearlyNet());

        //   ---   Public Methods   ---

        /// <summary>
        /// Converts the value of a number box, which is <see cref="double.NaN"/> while it is empty.
        /// </summary>
        public static decimal ToAmount(double value) => double.IsNaN(value) ? 0m : (decimal)value;

        public IncomeStream ToModel()
            => new()
            {
                Id = Id,
                Name = Name.Trim(),
                Amount = ToAmount(Amount),
                PeriodCount = IsCustomPeriod ? GetPeriodCount() : 1,
                PeriodUnit = (TimeUnit)(IsCustomPeriod ? TimeUnitIndex : PeriodIndex),
                ColorIndex = ColorIndex,
                SortOrder = SortOrder,
                Deductions = [.. Deductions.Select((deduction, index) => deduction.ToModel(Id, index))]
            };

        public void RemoveDeduction(DeductionViewModel deduction)
        {
            deduction.Changed -= Deduction_Changed;
            Deductions.Remove(deduction);
            NotifyChanged();
        }

        /// <summary>
        /// Updates which directions the income stream can be moved to.
        /// </summary>
        public void NotifyPositionChanged()
        {
            MoveUpCommand.NotifyCanExecuteChanged();
            MoveDownCommand.NotifyCanExecuteChanged();
        }

        //   ---   Commands   ---

        [RelayCommand]
        private async Task AddDeductionAsync()
        {
            DeductionViewModel deduction = new(new IncomeDeduction(), this, _dialogs);

            if (!await _dialogs.EditNewDeductionAsync(deduction))
                return;

            AddDeduction(deduction);
            NotifyChanged();
        }

        [RelayCommand]
        private async Task RenameAsync()
        {
            if (await _dialogs.RenameAsync(Name) is string name)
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
            if (await _dialogs.ConfirmDeleteIncomeStreamAsync(Name))
                await _owner.DeleteAsync(this);
        }

        //   ---   Private Methods   ---

        private void AddDeduction(DeductionViewModel deduction)
        {
            deduction.Changed += Deduction_Changed;
            Deductions.Add(deduction);
        }

        private void Deduction_Changed(object? sender, EventArgs e) => NotifyChanged();

        private int GetPeriodCount()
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
                unit.UpdateText(GetPeriodCount());

            NotifyChanged();
        }

        partial void OnTimeUnitIndexChanged(int value) => NotifyChanged();

        private void NotifyChanged()
        {
            // The values are still being set by the constructor before.
            if (!_isInitialized)
                return;

            OnPropertyChanged(nameof(MonthlyIncome));
            OnPropertyChanged(nameof(YearlyIncome));
            Changed?.Invoke(this, EventArgs.Empty);
        }
    }
}
