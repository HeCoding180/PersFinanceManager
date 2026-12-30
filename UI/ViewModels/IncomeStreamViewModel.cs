using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Dialogs;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a single income stream. The balance is the income after deductions.
    /// </summary>
    public sealed partial class IncomeStreamViewModel : RecurringItemViewModel
    {
        public IncomeStreamViewModel(IncomeStream stream, IncomeStreamsViewModel owner, IDialogService dialogs)
            : base(stream, owner, dialogs)
        {
            foreach (IncomeDeduction deduction in stream.Deductions)
                AddDeduction(new DeductionViewModel(deduction, this, dialogs));

            CompleteInitialization();
        }

        //   ---   Properties   ---

        public ObservableCollection<DeductionViewModel> Deductions { get; } = [];

        //   ---   Public Methods   ---

        public override IncomeStream ToModel()
            => new()
            {
                Id = Id,
                Name = Name.Trim(),
                Amount = ToAmount(Amount),
                PeriodCount = SelectedPeriodCount,
                PeriodUnit = SelectedPeriodUnit,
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

        //   ---   Commands   ---

        [RelayCommand]
        private async Task AddDeductionAsync()
        {
            DeductionViewModel deduction = new(new IncomeDeduction(), this, Dialogs);

            if (!await Dialogs.EditNewDeductionAsync(deduction))
                return;

            AddDeduction(deduction);
            NotifyChanged();
        }

        //   ---   Protected Methods   ---

        protected override Task<bool> ConfirmDeleteAsync() => Dialogs.ConfirmDeleteIncomeStreamAsync(Name);

        //   ---   Private Methods   ---

        private void AddDeduction(DeductionViewModel deduction)
        {
            deduction.Changed += Deduction_Changed;
            Deductions.Add(deduction);
        }

        private void Deduction_Changed(object? sender, EventArgs e) => NotifyChanged();
    }
}
