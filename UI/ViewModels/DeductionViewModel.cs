using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Configuration;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Dialogs;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a deduction of an income stream.
    /// </summary>
    public sealed partial class DeductionViewModel : ObservableObject
    {
        private const double MAXIMUM_PERCENTAGE = 100;

        private readonly Guid _id;
        private readonly IncomeStreamViewModel _owner;
        private readonly IDialogService _dialogs;

        public DeductionViewModel(IncomeDeduction deduction, IncomeStreamViewModel owner, IDialogService dialogs)
        {
            _id = deduction.Id;
            _owner = owner;
            _dialogs = dialogs;

            Name = deduction.Name;
            TypeIndex = (int)deduction.Type;
            Value = (double)deduction.Value;
        }

        //   ---   Events   ---

        /// <summary>
        /// Raised when the user changed a value that has to be saved.
        /// </summary>
        public event EventHandler? Changed;

        //   ---   Properties   ---

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasName))]
        public partial string Name { get; set; }

        public bool HasName => !string.IsNullOrWhiteSpace(Name);

        /// <summary>
        /// Gets or sets the percentage or amount. This is <see cref="double.NaN"/> while the number box is empty.
        /// </summary>
        [ObservableProperty]
        public partial double Value { get; set; }

        /// <summary>
        /// Gets or sets the selected <see cref="DeductionType"/>.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(MaximumValue))]
        public partial int TypeIndex { get; set; }

        public double MaximumValue
            => TypeIndex == (int)DeductionType.Percentage ? MAXIMUM_PERCENTAGE : RecurringItemViewModel.MAXIMUM_AMOUNT;

        public string CurrencyCode { get; } = ConfigManager.Config.Currency.ToString();

        //   ---   Public Methods   ---

        public IncomeDeduction ToModel(Guid incomeStreamId, int sortOrder)
            => new()
            {
                Id = _id,
                IncomeStreamId = incomeStreamId,
                Name = Name.Trim(),
                Type = (DeductionType)TypeIndex,
                Value = RecurringItemViewModel.ToAmount(Value),
                SortOrder = sortOrder
            };

        //   ---   Commands   ---

        [RelayCommand]
        private async Task RenameAsync()
        {
            if (await _dialogs.RenameAsync(Name) is string name)
                Name = name;
        }

        [RelayCommand]
        private void Delete() => _owner.RemoveDeduction(this);

        //   ---   Private Methods   ---

        partial void OnNameChanged(string value) => NotifyChanged();

        partial void OnValueChanged(double value) => NotifyChanged();

        partial void OnTypeIndexChanged(int value)
        {
            // Limit the value here already, so an invalid percentage is never calculated with or saved.
            if (Value > MaximumValue)
                Value = MaximumValue;
            else
                NotifyChanged();
        }

        private void NotifyChanged() => Changed?.Invoke(this, EventArgs.Empty);
    }
}
