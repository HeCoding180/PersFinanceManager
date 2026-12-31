using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Database;
using PersFinanceManager.Import;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.Formatting;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the variable expenses. Every change is saved immediately.
    /// </summary>
    public sealed partial class VariableExpensesViewModel(
        StaticExpensesViewModel staticExpenses, IDialogService dialogs) : DatabaseViewModel
    {
        private readonly Dictionary<Guid, Beneficiary> _beneficiaries = [];
        private readonly List<BeneficiaryRule> _rules = [];
        private readonly List<PaymentLink> _links = [];

        /// <summary>
        /// The payments that are not displayed, as they belong to static expenses or savings.
        /// </summary>
        private readonly List<VariableExpense> _linkedExpenses = [];

        private ExpenseClassifier _classifier = new([], [], []);
        private List<ExpenseCategory> _categories = [];
        private ExpenseCategoryOptions _categoryOptions = new([]);
        private bool _isRefreshing;

        /// <summary>
        /// The month whose filter changed while everything is refreshed.
        /// </summary>
        private VariableExpenseMonthViewModel? _refreshedFilterMonth;

        //   ---   Events   ---

        /// <summary>
        /// Raised before a month displays the expenses of another category, or all of them again.
        /// </summary>
        public event EventHandler<VariableExpenseMonthViewModel>? FilterChanging;

        /// <summary>
        /// Raised after a month displays the expenses of another category, or all of them again.
        /// </summary>
        public event EventHandler<VariableExpenseMonthViewModel>? FilterChanged;

        //   ---   Properties   ---

        /// <summary>
        /// Gets the months that contain expenses, starting with the newest one.
        /// </summary>
        public ObservableCollection<VariableExpenseMonthViewModel> Months { get; } = [];

        /// <summary>
        /// Gets whether there are no expenses. This is <see langword="false"/> while they are loaded.
        /// </summary>
        [ObservableProperty]
        public partial bool IsEmpty { get; private set; }

        [ObservableProperty]
        public partial bool HasExpenses { get; private set; }

        /// <summary>
        /// Gets by how much the expenses change the balance in an average month.
        /// </summary>
        [ObservableProperty]
        public partial string AverageBalance { get; private set; } = "";

        /// <summary>
        /// Gets a text that describes which months the average is calculated from.
        /// </summary>
        [ObservableProperty]
        public partial string AverageDescription { get; private set; } = "";

        /// <summary>
        /// Gets the average expenses per month by category.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(AverageAmounts))]
        public partial IReadOnlyList<BreakdownItem> AverageBreakdown { get; private set; } = [];

        public IReadOnlyList<CategoryAmountViewModel> AverageAmounts
            => AverageBreakdown.Select(item => new CategoryAmountViewModel(item)).ToList();

        //   ---   Public Methods   ---

        public void OnFilterChanging(VariableExpenseMonthViewModel month) => FilterChanging?.Invoke(this, month);

        public void OnFilterChanged(VariableExpenseMonthViewModel month)
        {
            // The other months can still change while everything is refreshed.
            if (_isRefreshing)
                _refreshedFilterMonth = month;
            else
                FilterChanged?.Invoke(this, month);
        }

        /// <summary>
        /// Lets the user change or clear the category of an expense or its beneficiary.
        /// </summary>
        public async Task EditCategoryAsync(VariableExpenseViewModel item)
        {
            await dialogs.WaitForClosingAsync();

            int loadAttempt = LoadAttempt;
            Beneficiary? beneficiary = _classifier.GetBeneficiary(item.Expense);

            CategoryAssignmentViewModel assignment = new(
                item.Expense,
                item.Expense.GetEffectiveCategoryId(beneficiary),
                beneficiary?.Name,
                _categoryOptions,
                CreateCategoryAsync);

            // The database could have been changed while the dialog was open.
            if (!await dialogs.AssignCategoryAsync(assignment) || loadAttempt != LoadAttempt)
                return;

            if (assignment.IsForBeneficiary && beneficiary is not null)
            {
                beneficiary = new Beneficiary
                {
                    Id = beneficiary.Id,
                    Name = beneficiary.Name,
                    CategoryId = assignment.CategoryId
                };

                _beneficiaries[beneficiary.Id] = beneficiary;
                item.Expense = CopyWithCategory(item.Expense, hasOwnCategory: false, categoryId: null);
            }
            else
            {
                beneficiary = null;
                item.Expense = CopyWithCategory(item.Expense, hasOwnCategory: true, assignment.CategoryId);
            }

            Refresh();
            await RunDatabaseOperationAsync(() => VariableExpenseStore.UpdateAsync(item.Expense, beneficiary));
        }

        /// <summary>
        /// Lets the user assign a beneficiary to an expense or to all with a similar description.
        /// </summary>
        public async Task SetBeneficiaryAsync(VariableExpenseViewModel item)
        {
            await dialogs.WaitForClosingAsync();

            int loadAttempt = LoadAttempt;
            string text = _classifier.GetText(item.Expense);
            BeneficiaryRule? currentRule = _classifier.GetRule(text);

            // Other rules are kept, as they can also apply to other expenses.
            BeneficiaryRule? replacedRule = currentRule?.MatchType == DescriptionMatchType.Exact ? currentRule : null;
            List<BeneficiaryRule> remainingRules = [.. _rules.Where(rule => rule != replacedRule)];

            // A rule doesn't change other expenses with their own beneficiary.
            List<string> texts = [.. GetExpenses()
                .Where(expense => expense == item.Expense || expense.OwnBeneficiaryId is null)
                .Select(_classifier.GetText)];

            DescriptionFilterViewModel filter = new(DescriptionMatchType.Exact, text, (matchType, pattern) =>
            {
                BeneficiaryRule rule = new() { MatchType = matchType, Pattern = pattern };
                ExpenseClassifier classifier = new([], remainingRules.Append(rule), []);
                return texts.Count(other => classifier.GetRule(other) == rule);
            });

            BeneficiaryAssignmentViewModel assignment = new(
                item.Beneficiary == text ? "" : item.Beneficiary,
                _beneficiaries.Values.Select(existing => existing.Name).Order(StringComparer.CurrentCultureIgnoreCase).ToList(),
                filter,
                hasText: text.Length > 0,
                hasOwnBeneficiary: item.Expense.OwnBeneficiaryId is not null);

            // The database could have been changed while the dialog was open.
            if (!await dialogs.AssignBeneficiaryAsync(assignment) || loadAttempt != LoadAttempt)
                return;

            Beneficiary? beneficiary = _beneficiaries.Values.FirstOrDefault(
                existing => existing.Name.Equals(assignment.TrimmedName, StringComparison.OrdinalIgnoreCase));
            Beneficiary? newBeneficiary = beneficiary is null && assignment.TrimmedName.Length > 0
                ? new Beneficiary { Name = assignment.TrimmedName }
                : null;

            if (newBeneficiary is not null)
                _beneficiaries.Add(newBeneficiary.Id, newBeneficiary);

            if (assignment.IsForExpense)
            {
                item.Expense = CopyWithBeneficiary(item.Expense, (beneficiary ?? newBeneficiary)?.Id);

                Refresh();
                await RunDatabaseOperationAsync(() => VariableExpenseStore.UpdateBeneficiaryAsync(item.Expense, newBeneficiary));
                return;
            }

            // The rule wouldn't have an effect on this expense otherwise.
            VariableExpense? changedExpense = item.Expense.OwnBeneficiaryId is null ? null : CopyWithBeneficiary(item.Expense, null);

            if (changedExpense is not null)
                item.Expense = changedExpense;

            BeneficiaryRule newRule = new()
            {
                BeneficiaryId = (beneficiary ?? newBeneficiary!).Id,
                MatchType = filter.MatchType,
                Pattern = filter.TrimmedPattern
            };

            _rules.Clear();
            _rules.AddRange(remainingRules.Append(newRule));

            Refresh();
            await RunDatabaseOperationAsync(() => BeneficiaryRuleStore.AddAsync(newRule, newBeneficiary, replacedRule, changedExpense));
        }

        /// <summary>
        /// Lets the user link an expense and similar ones to a static expense or a saving.
        /// </summary>
        public async Task LinkAsync(VariableExpenseViewModel item, LinkTargetType type)
        {
            await dialogs.WaitForClosingAsync();

            int loadAttempt = LoadAttempt;
            await RunDatabaseOperationAsync(() => LinkAsync(item, type, targetId: null, loadAttempt));
        }

        /// <summary>
        /// Lets the user create a static expense from a variable one and link both afterwards.
        /// </summary>
        public async Task CreateStaticExpenseAsync(VariableExpenseViewModel item)
        {
            await dialogs.WaitForClosingAsync();

            int loadAttempt = LoadAttempt;

            await RunDatabaseOperationAsync(async () =>
            {
                StaticExpense? created = await staticExpenses.CreateAsync(new StaticExpense
                {
                    Name = item.Beneficiary,
                    Amount = item.Expense.Amount,
                    PeriodUnit = TimeUnit.Month,
                    CategoryId = item.Expense.GetEffectiveCategoryId(_classifier.GetBeneficiary(item.Expense))
                });

                if (loadAttempt != LoadAttempt)
                    return;

                // The user can also add categories in the dialog of the static expense, even if it is canceled afterwards.
                SetCategories(await ExpenseCategoryStore.LoadAsync());
                Refresh();

                if (created is not null)
                    await LinkAsync(item, LinkTargetType.StaticExpense, created.Id, loadAttempt);
            });
        }

        public async Task DeleteAsync(VariableExpenseViewModel item)
        {
            string name = item.Beneficiary.Length > 0 ? item.Beneficiary : item.Description;

            if (!await dialogs.ConfirmDeleteVariableExpenseAsync(name)
                || Months.FirstOrDefault(month => month.Expenses.Contains(item)) is not VariableExpenseMonthViewModel month)
            {
                return;
            }

            month.Expenses.Remove(item);

            if (month.Expenses.Count == 0)
                Months.Remove(month);

            Refresh();
            await RunDatabaseOperationAsync(() => VariableExpenseStore.DeleteAsync(item.Expense.Id));
        }

        public async Task DeleteMonthAsync(VariableExpenseMonthViewModel month)
        {
            if (!await dialogs.ConfirmDeleteExpenseMonthAsync(month.Title) || !Months.Remove(month))
                return;

            _linkedExpenses.RemoveAll(expense => VariableExpenseAverage.GetMonth(expense.Date) == month.Month);

            Refresh();
            await RunDatabaseOperationAsync(() => VariableExpenseStore.DeleteMonthAsync(month.Month));
        }

        //   ---   Commands   ---

        /// <summary>
        /// Lets the user import expenses from a CSV file.
        /// </summary>
        [RelayCommand(CanExecute = nameof(IsLoaded))]
        private async Task ImportAsync()
        {
            int loadAttempt = LoadAttempt;

            await RunDatabaseOperationAsync(async () =>
            {
                if (await dialogs.PickCsvFileAsync() is not string path)
                    return;

                string text = await CsvReader.ReadTextAsync(path);
                CsvImportViewModel import = new(Path.GetFileName(path), text, GetExpenses().Select(ToImportedExpense).ToList());

                // The database could have been changed while the dialog was open.
                if (!await dialogs.ImportCsvAsync(import) || loadAttempt != LoadAttempt)
                    return;

                import.SaveFormat();
                await AddAsync(import.NewExpenses);

                // The page could have been closed while the expenses were saved.
                if (loadAttempt == LoadAttempt)
                    await ReloadAsync();
            });
        }

        //   ---   Protected Methods   ---

        protected override void Clear()
        {
            Months.Clear();
            _beneficiaries.Clear();
            _rules.Clear();
            _links.Clear();
            _linkedExpenses.Clear();
            Refresh();
        }

        protected override async Task<Action> LoadAsync()
        {
            List<ExpenseCategory> categories = await ExpenseCategoryStore.LoadAsync();
            List<Beneficiary> beneficiaries = await VariableExpenseStore.LoadBeneficiariesAsync();
            List<BeneficiaryRule> rules = await BeneficiaryRuleStore.LoadAsync();
            List<StaticExpenseLink> staticExpenseLinks = await PaymentLinkStore.LoadAsync<StaticExpenseLink>();
            List<SavingLink> savingLinks = await PaymentLinkStore.LoadAsync<SavingLink>();
            List<VariableExpense> expenses = await VariableExpenseStore.LoadAsync();

            return () =>
            {
                SetCategories(categories);

                foreach (Beneficiary beneficiary in beneficiaries)
                    _beneficiaries.Add(beneficiary.Id, beneficiary);

                _rules.AddRange(rules);
                _links.AddRange(staticExpenseLinks);
                _links.AddRange(savingLinks);
                UpdateClassifier();
                _linkedExpenses.AddRange(expenses.Where(_classifier.IsLinked));

                foreach (IGrouping<DateOnly, VariableExpense> group in expenses
                    .Except(_linkedExpenses)
                    .GroupBy(expense => VariableExpenseAverage.GetMonth(expense.Date)))
                {
                    VariableExpenseMonthViewModel month = new(group.Key, this);

                    foreach (VariableExpense expense in group)
                        month.Expenses.Add(new VariableExpenseViewModel(expense, this));

                    // Update the month before it is displayed.
                    UpdateMonth(month);
                    Months.Add(month);
                }

                Refresh();
            };
        }

        //   ---   Private Methods   ---

        private static VariableExpense CopyWithCategory(VariableExpense expense, bool hasOwnCategory, Guid? categoryId)
            => Copy(expense, expense.OwnBeneficiaryId, hasOwnCategory, categoryId);

        private static VariableExpense CopyWithBeneficiary(VariableExpense expense, Guid? ownBeneficiaryId)
            => Copy(expense, ownBeneficiaryId, expense.HasOwnCategory, expense.CategoryId);

        private static VariableExpense Copy(
            VariableExpense expense, Guid? ownBeneficiaryId, bool hasOwnCategory, Guid? categoryId)
            => new()
            {
                Id = expense.Id,
                BeneficiaryId = expense.BeneficiaryId,
                OwnBeneficiaryId = ownBeneficiaryId,
                Description = expense.Description,
                Amount = expense.Amount,
                Date = expense.Date,
                Time = expense.Time,
                HasOwnCategory = hasOwnCategory,
                CategoryId = categoryId
            };

        /// <summary>
        /// Gets all imported expenses, including the ones that are not displayed.
        /// </summary>
        private IEnumerable<VariableExpense> GetExpenses()
            => Months.SelectMany(month => month.Expenses).Select(item => item.Expense).Concat(_linkedExpenses);

        private async Task LinkAsync(VariableExpenseViewModel item, LinkTargetType type, Guid? targetId, int loadAttempt)
        {
            Beneficiary? beneficiary = _classifier.GetBeneficiary(item.Expense);
            List<string> texts = [.. GetExpenses().Select(_classifier.GetText)];

            DescriptionFilterViewModel filter = new(
                DescriptionMatchType.Exact,
                _classifier.GetText(item.Expense),
                (matchType, pattern) => texts.Count(new StaticExpenseLink { MatchType = matchType, Pattern = pattern }.IsMatch));

            IReadOnlyList<RecurringItem> targets = type == LinkTargetType.Saving
                ? await SavingStore.LoadAsync()
                : await StaticExpenseStore.LoadAsync();
            LinkAssignmentViewModel assignment = new(type, targets, targetId, beneficiary?.Name, filter);

            // The database could have been changed while the dialog was open.
            if (!await dialogs.AssignLinkAsync(assignment)
                || loadAttempt != LoadAttempt
                || assignment.TargetId is not Guid selectedId)
            {
                return;
            }

            // The description is not compared if the beneficiary is linked.
            Guid? beneficiaryId = assignment.IsForBeneficiary ? beneficiary?.Id : null;
            string linkedPattern = assignment.IsForBeneficiary ? "" : filter.TrimmedPattern;

            PaymentLink link = type == LinkTargetType.Saving
                ? new SavingLink
                {
                    SavingId = selectedId,
                    BeneficiaryId = beneficiaryId,
                    MatchType = filter.MatchType,
                    Pattern = linkedPattern
                }
                : new StaticExpenseLink
                {
                    StaticExpenseId = selectedId,
                    BeneficiaryId = beneficiaryId,
                    MatchType = filter.MatchType,
                    Pattern = linkedPattern
                };

            await PaymentLinkStore.AddAsync(link);

            if (loadAttempt != LoadAttempt)
                return;

            _links.Add(link);
            Refresh();
        }

        private void SetCategories(List<ExpenseCategory> categories)
        {
            _categories = categories;
            _categoryOptions = new ExpenseCategoryOptions(categories);
        }

        /// <summary>
        /// Stops displaying the expenses that belong to static expenses or savings.
        /// </summary>
        private void RemoveLinkedExpenses()
        {
            foreach (VariableExpenseMonthViewModel month in Months.ToList())
            {
                foreach (VariableExpenseViewModel item in month.Expenses.Where(item => _classifier.IsLinked(item.Expense)).ToList())
                {
                    month.Expenses.Remove(item);
                    _linkedExpenses.Add(item.Expense);
                }

                if (month.Expenses.Count == 0)
                    Months.Remove(month);
            }
        }

        private ImportedExpense ToImportedExpense(VariableExpense expense)
            => new(
                expense.Date,
                expense.Time,
                _classifier.GetImportedBeneficiary(expense)?.Name ?? "",
                expense.Description,
                expense.Amount);

        /// <summary>
        /// Saves imported expenses. New beneficiaries are created for unknown names.
        /// </summary>
        private Task AddAsync(IEnumerable<ImportedExpense> imported)
        {
            Dictionary<string, Beneficiary> beneficiaries = new(StringComparer.OrdinalIgnoreCase);

            foreach (Beneficiary beneficiary in _beneficiaries.Values)
                beneficiaries.TryAdd(beneficiary.Name, beneficiary);

            List<Beneficiary> newBeneficiaries = [];
            List<VariableExpense> expenses = [];

            foreach (ImportedExpense expense in imported)
            {
                Beneficiary? beneficiary = null;

                if (expense.Beneficiary.Length > 0 && !beneficiaries.TryGetValue(expense.Beneficiary, out beneficiary))
                {
                    beneficiary = new Beneficiary { Name = expense.Beneficiary };
                    beneficiaries.Add(beneficiary.Name, beneficiary);
                    newBeneficiaries.Add(beneficiary);
                }

                expenses.Add(new VariableExpense
                {
                    BeneficiaryId = beneficiary?.Id,
                    Description = expense.Description,
                    Amount = expense.Amount,
                    Date = expense.Date,
                    Time = expense.Time
                });
            }

            return VariableExpenseStore.AddAsync(newBeneficiaries, expenses);
        }

        /// <summary>
        /// Lets the user add a category.
        /// </summary>
        private async Task<ExpenseCategory?> CreateCategoryAsync(ExpenseCategoryOptions options)
        {
            ExpenseCategoryEditorViewModel editor = new(options.CreateNew(), isNew: true);

            // The database could have been changed while the dialog was open.
            if (!await dialogs.EditExpenseCategoryAsync(editor) || options != _categoryOptions)
                return null;

            ExpenseCategory category = editor.ToModel();
            _categories.Add(category);
            options.Add(category);

            await RunDatabaseOperationAsync(() => ExpenseCategoryStore.SaveAsync(category));
            return category;
        }

        /// <summary>
        /// Updates everything that is calculated from the expenses and their categories.
        /// </summary>
        private void Refresh()
        {
            _isRefreshing = true;
            _refreshedFilterMonth = null;

            UpdateClassifier();
            RemoveLinkedExpenses();

            foreach (VariableExpenseMonthViewModel month in Months)
                UpdateMonth(month);

            UpdateAverage();

            HasExpenses = Months.Count > 0;
            IsEmpty = IsLoaded && !HasExpenses;
            ImportCommand.NotifyCanExecuteChanged();

            _isRefreshing = false;

            if (_refreshedFilterMonth is VariableExpenseMonthViewModel filteredMonth)
                FilterChanged?.Invoke(this, filteredMonth);
        }

        private void UpdateClassifier() => _classifier = new ExpenseClassifier(_beneficiaries.Values, _rules, _links);

        private void UpdateMonth(VariableExpenseMonthViewModel month)
        {
            foreach (VariableExpenseViewModel item in month.Expenses)
            {
                Beneficiary? beneficiary = _classifier.GetBeneficiary(item.Expense);
                Guid? categoryId = item.Expense.GetEffectiveCategoryId(beneficiary);

                item.UpdateBeneficiary(beneficiary?.Name ?? "", _classifier.GetText(item.Expense));
                item.UpdateCategory(_categoryOptions.Items[_categoryOptions.GetIndex(categoryId)]);
            }

            month.UpdateTotals(
                CreateBreakdown(month.Expenses.Select(item => item.Expense), monthCount: 1),
                _linkedExpenses.FindAll(expense => VariableExpenseAverage.GetMonth(expense.Date) == month.Month));
        }

        private void UpdateAverage()
        {
            IReadOnlySet<DateOnly> includedMonths = VariableExpenseAverage.SelectMonths(
                Months.Select(month => month.Month), DateOnly.FromDateTime(DateTime.Today));
            List<VariableExpenseMonthViewModel> months = [.. Months.Where(month => includedMonths.Contains(month.Month))];

            IReadOnlyList<BreakdownItem> breakdown = CreateBreakdown(
                months.SelectMany(month => month.Expenses).Select(item => item.Expense), Math.Max(1, months.Count));

            AverageBreakdown = breakdown;
            AverageBalance = AmountFormatter.Format(breakdown.Sum(item => item.MonthlyAmount));
            AverageDescription = string.Format(
                ResourceManager.GetString(months.Count < Months.Count
                    ? "VariableExpensesView/AverageDescriptionWithoutCurrent"
                    : "VariableExpensesView/AverageDescription"),
                months.Count,
                ResourceManager.GetWordString("Month", months.Count));
        }

        private IReadOnlyList<BreakdownItem> CreateBreakdown(IEnumerable<VariableExpense> expenses, int monthCount)
            => ExpenseBreakdown.Create(
                expenses.Select(expense => (expense.GetEffectiveCategoryId(_classifier.GetBeneficiary(expense)), expense.Amount)),
                _categories,
                ResourceManager.GetString("VariableExpensesView/Uncategorized"),
                monthCount);
    }
}
