using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Configuration;
using PersFinanceManager.Database;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Dialogs;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the expense settings page. Every change is saved immediately.
    /// </summary>
    public sealed partial class ExpenseSettingsViewModel(IDialogService dialogs) : DatabaseViewModel
    {
        private readonly Dictionary<Guid, Beneficiary> _beneficiaries = [];
        private List<BeneficiaryRule> _rules = [];
        private List<VariableExpense> _expenses = [];

        /// <summary>
        /// Gets the selectable numbers of static expenses with their own color, from 0 to the number of colors.
        /// </summary>
        public IReadOnlyList<string> ColoredExpenseCounts { get; }
            = Enumerable.Range(0, Enum.GetValues<ItemColor>().Length + 1).Select(count => count.ToString()).ToList();

        /// <summary>
        /// Gets or sets the selected entry of <see cref="ColoredExpenseCounts"/>, which is the same as the number.
        /// </summary>
        [ObservableProperty]
        public partial int ColoredExpenseCountIndex { get; set; }
            = Math.Clamp(ConfigManager.Config.ColoredExpenseCount, 0, Enum.GetValues<ItemColor>().Length);

        public ObservableCollection<ExpenseCategoryViewModel> Categories { get; } = [];

        /// <summary>
        /// Gets the beneficiaries that have rules, but no category.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasUncategorizedFilters))]
        public partial IReadOnlyList<CategoryFilterViewModel> UncategorizedFilters { get; private set; } = [];

        public bool HasUncategorizedFilters => UncategorizedFilters.Count > 0;

        //   ---   Public Methods   ---

        public async Task EditAsync(ExpenseCategoryViewModel category)
        {
            ExpenseCategoryEditorViewModel editor = new(category.ToModel(), isNew: false);

            // The database could have been changed while the dialog was open.
            if (!await dialogs.EditExpenseCategoryAsync(editor) || !Categories.Contains(category))
                return;

            category.Update(editor.ToModel());
            await SaveAsync(category);
        }

        public bool CanMove(ExpenseCategoryViewModel category, int offset)
        {
            int index = Categories.IndexOf(category);
            return index >= 0 && index + offset >= 0 && index + offset < Categories.Count;
        }

        /// <summary>
        /// Swaps a category with one of its neighbors.
        /// </summary>
        /// <param name="category">The category to move.</param>
        /// <param name="offset">-1 to move it up, 1 to move it down.</param>
        public async Task MoveAsync(ExpenseCategoryViewModel category, int offset)
        {
            if (!CanMove(category, offset))
                return;

            int index = Categories.IndexOf(category);
            ExpenseCategoryViewModel neighbor = Categories[index + offset];

            (category.SortOrder, neighbor.SortOrder) = (neighbor.SortOrder, category.SortOrder);
            Categories.Move(index, index + offset);

            Refresh();
            await SaveAsync(category, neighbor);
        }

        public async Task DeleteAsync(ExpenseCategoryViewModel category)
        {
            if (!await dialogs.ConfirmDeleteExpenseCategoryAsync(category.Name) || !Categories.Remove(category))
                return;

            foreach (Beneficiary beneficiary in _beneficiaries.Values.Where(other => other.CategoryId == category.Id).ToList())
                _beneficiaries[beneficiary.Id] = new Beneficiary { Id = beneficiary.Id, Name = beneficiary.Name };

            Refresh();
            await RunDatabaseOperationAsync(() => ExpenseCategoryStore.DeleteAsync(category.Id));
        }

        /// <summary>
        /// Lets the user edit a beneficiary with its category and rules.
        /// </summary>
        public async Task EditFilterAsync(CategoryFilterViewModel filter)
        {
            int loadAttempt = LoadAttempt;
            Guid id = filter.Beneficiary.Id;
            ExpenseClassifier classifier = new(_beneficiaries.Values, [], []);
            List<string> texts = [.. _expenses.Select(classifier.GetText)];

            BeneficiaryEditorViewModel editor = new(
                filter.Beneficiary,
                filter.Rules,
                new ExpenseCategoryOptions(Categories.Select(category => category.ToModel())),
                _beneficiaries.Values.Where(beneficiary => beneficiary.Id != id).Select(beneficiary => beneficiary.Name).ToList(),
                canRename: !_expenses.Exists(expense => expense.BeneficiaryId == id),
                (matchType, pattern) => texts.Count(new BeneficiaryRule { MatchType = matchType, Pattern = pattern }.IsMatch));

            // The database could have been changed while the dialog was open.
            if (await dialogs.EditBeneficiaryAsync(editor) && loadAttempt == LoadAttempt)
                await UpdateBeneficiaryAsync(editor.ToModel(), editor.GetRules());
        }

        /// <summary>
        /// Removes a beneficiary from its category. If it doesn't have one, its rules are deleted.
        /// </summary>
        public async Task RemoveFilterAsync(CategoryFilterViewModel filter)
        {
            int loadAttempt = LoadAttempt;

            if (filter.Beneficiary.CategoryId is null
                && (!await dialogs.ConfirmDeleteBeneficiaryRulesAsync(filter.Name) || loadAttempt != LoadAttempt))
            {
                return;
            }

            await UpdateBeneficiaryAsync(
                new Beneficiary { Id = filter.Beneficiary.Id, Name = filter.Name },
                filter.Beneficiary.CategoryId is null ? [] : filter.Rules);
        }

        //   ---   Commands   ---

        [RelayCommand(CanExecute = nameof(IsLoaded))]
        private async Task AddAsync()
        {
            int loadAttempt = LoadAttempt;

            ExpenseCategory defaults = new()
            {
                ColorIndex = ColorSelector.GetNextColorIndex(Categories.Select(existing => existing.ColorIndex)),
                SortOrder = Categories.Count == 0 ? 0 : Categories[^1].SortOrder + 1
            };

            ExpenseCategoryEditorViewModel editor = new(defaults, isNew: true);

            // The database could have been changed while the dialog was open.
            if (!await dialogs.EditExpenseCategoryAsync(editor) || loadAttempt != LoadAttempt)
                return;

            ExpenseCategoryViewModel category = new(editor.ToModel(), this);
            Categories.Add(category);

            Refresh();
            await SaveAsync(category);
        }

        //   ---   Protected Methods   ---

        protected override void Clear()
        {
            Categories.Clear();
            _beneficiaries.Clear();
            _rules = [];
            _expenses = [];
            Refresh();
        }

        protected override async Task<Action> LoadAsync()
        {
            List<ExpenseCategory> categories = await ExpenseCategoryStore.LoadAsync();
            List<Beneficiary> beneficiaries = await VariableExpenseStore.LoadBeneficiariesAsync();
            List<BeneficiaryRule> rules = await BeneficiaryRuleStore.LoadAsync();
            List<VariableExpense> expenses = await VariableExpenseStore.LoadAsync();

            return () =>
            {
                foreach (Beneficiary beneficiary in beneficiaries)
                    _beneficiaries.Add(beneficiary.Id, beneficiary);

                _rules = rules;
                _expenses = expenses;

                foreach (ExpenseCategory category in categories)
                    Categories.Add(new ExpenseCategoryViewModel(category, this));

                Refresh();
            };
        }

        //   ---   Private Methods   ---

        partial void OnColoredExpenseCountIndexChanged(int value)
        {
            // This is -1 if nothing is selected.
            if (value >= 0)
                ConfigManager.Config.ColoredExpenseCount = value;
        }

        private Task SaveAsync(params ExpenseCategoryViewModel[] categories)
            => RunDatabaseOperationAsync(
                () => ExpenseCategoryStore.SaveAsync([.. categories.Select(category => category.ToModel())]));

        private Task UpdateBeneficiaryAsync(Beneficiary beneficiary, IReadOnlyCollection<BeneficiaryRule> rules)
        {
            _beneficiaries[beneficiary.Id] = beneficiary;
            _rules = [.. _rules.Where(rule => rule.BeneficiaryId != beneficiary.Id), .. rules];

            Refresh();
            return RunDatabaseOperationAsync(() => BeneficiaryRuleStore.UpdateBeneficiaryAsync(beneficiary, rules));
        }

        private void UpdateFilters()
        {
            ILookup<Guid, BeneficiaryRule> rules = DescriptionFilter.OrderByPrecedence(_rules).ToLookup(rule => rule.BeneficiaryId);
            ILookup<Guid?, CategoryFilterViewModel> filters = _beneficiaries.Values
                .OrderBy(beneficiary => beneficiary.Name, StringComparer.CurrentCultureIgnoreCase)
                .Select(beneficiary => new CategoryFilterViewModel(beneficiary, rules[beneficiary.Id].ToList(), this))
                .ToLookup(filter => filter.Beneficiary.CategoryId);

            foreach (ExpenseCategoryViewModel category in Categories)
                category.Filters = filters[category.Id].ToList();

            UncategorizedFilters = filters[null].Where(filter => filter.Rules.Count > 0).ToList();
        }

        private void Refresh()
        {
            AddCommand.NotifyCanExecuteChanged();
            UpdateFilters();

            foreach (ExpenseCategoryViewModel category in Categories)
                category.NotifyPositionChanged();
        }
    }
}
