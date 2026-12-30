using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for editing a copy of a beneficiary and its rules.
    /// </summary>
    public sealed partial class BeneficiaryEditorViewModel : ObservableObject
    {
        private readonly Guid _id;
        private readonly ExpenseCategoryOptions _categories;
        private readonly IReadOnlyCollection<string> _otherNames;
        private readonly Func<DescriptionMatchType, string, int> _countMatches;

        /// <param name="beneficiary">The beneficiary to edit.</param>
        /// <param name="rules">The rules of the beneficiary.</param>
        /// <param name="categories">The categories to choose from.</param>
        /// <param name="otherNames">Names of all other beneficiaries, which can't be used again.</param>
        /// <param name="canRename">Whether the name can be changed. Otherwise, it is needed to recognize imported expenses.</param>
        /// <param name="countMatches">Gets the number of expenses a rule applies to.</param>
        public BeneficiaryEditorViewModel(
            Beneficiary beneficiary,
            IEnumerable<BeneficiaryRule> rules,
            ExpenseCategoryOptions categories,
            IReadOnlyCollection<string> otherNames,
            bool canRename,
            Func<DescriptionMatchType, string, int> countMatches)
        {
            _id = beneficiary.Id;
            _categories = categories;
            _otherNames = otherNames;
            _countMatches = countMatches;

            Name = beneficiary.Name;
            CanRename = canRename;
            CategoryIndex = categories.GetIndex(beneficiary.CategoryId);

            foreach (BeneficiaryRule rule in rules)
                InsertRule(Rules.Count, rule);
        }

        //   ---   Properties   ---

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsNameTaken))]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        public partial string Name { get; set; }

        public bool CanRename { get; }

        /// <summary>
        /// Gets whether there already is another beneficiary with this name.
        /// </summary>
        public bool IsNameTaken => _otherNames.Contains(Name.Trim(), StringComparer.OrdinalIgnoreCase);

        /// <summary>
        /// Gets the categories to choose from. The first one stands for no category.
        /// </summary>
        public ObservableCollection<ExpenseCategoryOption> Categories => _categories.Items;

        /// <summary>
        /// Gets or sets the selected entry of <see cref="Categories"/>.
        /// </summary>
        [ObservableProperty]
        public partial int CategoryIndex { get; set; }

        public ObservableCollection<BeneficiaryRuleEditorViewModel> Rules { get; } = [];

        public bool CanSave => Name.Trim().Length > 0 && !IsNameTaken && Rules.All(rule => rule.Filter.IsValid);

        //   ---   Public Methods   ---

        public Beneficiary ToModel()
            => new()
            {
                Id = _id,
                Name = Name.Trim(),
                CategoryId = _categories.GetId(CategoryIndex)
            };

        public List<BeneficiaryRule> GetRules() => [.. Rules.Select(rule => rule.ToModel(_id))];

        public void DeleteRule(BeneficiaryRuleEditorViewModel rule)
        {
            Rules.Remove(rule);
            OnPropertyChanged(nameof(CanSave));
        }

        //   ---   Commands   ---

        [RelayCommand]
        private void AddRule() => InsertRule(0, new BeneficiaryRule { MatchType = DescriptionMatchType.ContainsAll });

        //   ---   Private Methods   ---

        private void InsertRule(int index, BeneficiaryRule rule)
        {
            DescriptionFilterViewModel filter = new(rule.MatchType, rule.Pattern, _countMatches);
            filter.PropertyChanged += (_, _) => OnPropertyChanged(nameof(CanSave));

            Rules.Insert(index, new BeneficiaryRuleEditorViewModel(rule.Id, filter, this));
            OnPropertyChanged(nameof(CanSave));
        }
    }
}
