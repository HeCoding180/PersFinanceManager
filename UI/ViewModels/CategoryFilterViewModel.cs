using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a beneficiary in the list of a category, including the rules that assign expenses to it.
    /// </summary>
    public sealed partial class CategoryFilterViewModel(
        Beneficiary beneficiary, IReadOnlyList<BeneficiaryRule> rules, ExpenseSettingsViewModel owner)
    {
        public Beneficiary Beneficiary { get; } = beneficiary;

        public IReadOnlyList<BeneficiaryRule> Rules { get; } = rules;

        public string Name => Beneficiary.Name;

        /// <summary>
        /// Gets a text with one line per rule.
        /// </summary>
        public string Description { get; } = rules.Count == 0
            ? ResourceManager.GetString("ExpenseSettingsPage/NoRules")
            : string.Join(Environment.NewLine, rules.Select(DescriptionFilterFormatter.Format));

        /// <summary>
        /// Gets the text of the menu item that removes the filter.
        /// </summary>
        public string RemoveText { get; } = ResourceManager.GetString(
            beneficiary.CategoryId is null ? "ExpenseSettingsPage/DeleteRules" : "ExpenseSettingsPage/RemoveFromCategory");

        [RelayCommand]
        private Task EditAsync() => owner.EditFilterAsync(this);

        [RelayCommand]
        private Task RemoveAsync() => owner.RemoveFilterAsync(this);
    }
}
