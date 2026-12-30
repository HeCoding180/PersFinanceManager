using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a rule while its beneficiary is edited.
    /// </summary>
    public sealed partial class BeneficiaryRuleEditorViewModel(
        Guid id, DescriptionFilterViewModel filter, BeneficiaryEditorViewModel owner)
    {
        public DescriptionFilterViewModel Filter { get; } = filter;

        public BeneficiaryRule ToModel(Guid beneficiaryId)
            => new()
            {
                Id = id,
                BeneficiaryId = beneficiaryId,
                MatchType = Filter.MatchType,
                Pattern = Filter.TrimmedPattern
            };

        [RelayCommand]
        private void Delete() => owner.DeleteRule(this);
    }
}
