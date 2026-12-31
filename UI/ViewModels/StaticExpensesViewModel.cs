using PersFinanceManager.Configuration;
using PersFinanceManager.Database;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Dialogs;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the static expenses.
    /// </summary>
    public sealed partial class StaticExpensesViewModel(IDialogService dialogs) : RecurringItemsViewModel
    {
        private ExpenseCategoryOptions _categories = new([]);

        protected override int BalanceSign => -1;

        protected override int? ColorLimit
            => Math.Clamp(ConfigManager.Config.ColoredExpenseCount, 0, Enum.GetValues<ItemColor>().Length);

        //   ---   Public Methods   ---

        /// <summary>
        /// Lets the user add a category.
        /// </summary>
        /// <param name="categories">The categories to add it to.</param>
        /// <returns>The new category, or <see langword="null"/> if the user canceled.</returns>
        public async Task<ExpenseCategory?> CreateCategoryAsync(ExpenseCategoryOptions categories)
        {
            ExpenseCategoryEditorViewModel editor = new(categories.CreateNew(), isNew: true);

            // The database could have been changed while the dialog was open.
            if (!await dialogs.EditExpenseCategoryAsync(editor) || categories != _categories)
                return null;

            ExpenseCategory category = editor.ToModel();
            categories.Add(category);

            await RunDatabaseOperationAsync(() => ExpenseCategoryStore.SaveAsync(category));
            return category;
        }

        /// <summary>
        /// Lets the user create a static expense while another section is displayed.
        /// </summary>
        /// <param name="template">The initial values. Its position is not used.</param>
        /// <returns>The saved expense, or <see langword="null"/> if the user canceled.</returns>
        public async Task<StaticExpense?> CreateAsync(StaticExpense template)
        {
            _categories = new ExpenseCategoryOptions(await ExpenseCategoryStore.LoadAsync());
            List<StaticExpense> existing = await StaticExpenseStore.LoadAsync();

            StaticExpenseViewModel expense = new(template, _categories, CreateLinks([], []), this, dialogs)
            {
                SortOrder = existing.Count == 0 ? 0 : existing[^1].SortOrder + 1
            };

            if (!await dialogs.EditNewStaticExpenseAsync(expense))
                return null;

            StaticExpense created = expense.ToModel();
            await StaticExpenseStore.SaveAsync(created);
            return created;
        }

        //   ---   Protected Methods   ---

        protected override async Task<IReadOnlyList<RecurringItemViewModel>> LoadItemsAsync()
        {
            ExpenseCategoryOptions categories = new(await ExpenseCategoryStore.LoadAsync());
            List<StaticExpense> expenses = await StaticExpenseStore.LoadAsync();

            ILookup<Guid, StaticExpenseLink> links = (await PaymentLinkStore.LoadAsync<StaticExpenseLink>())
                .ToLookup(link => link.StaticExpenseId);
            Dictionary<Guid, string> beneficiaries = (await VariableExpenseStore.LoadBeneficiariesAsync())
                .ToDictionary(beneficiary => beneficiary.Id, beneficiary => beneficiary.Name);

            _categories = categories;
            return expenses.ConvertAll(expense => new StaticExpenseViewModel(
                expense,
                categories,
                CreateLinks(links[expense.Id], beneficiaries),
                this,
                dialogs));
        }

        protected override Task SaveItemsAsync(params RecurringItemViewModel[] items)
            => StaticExpenseStore.SaveAsync([.. items.Cast<StaticExpenseViewModel>().Select(item => item.ToModel())]);

        protected override Task DeleteItemAsync(Guid id) => StaticExpenseStore.DeleteAsync(id);

        protected override async Task<RecurringItemViewModel?> CreateItemAsync(int colorIndex, int sortOrder)
        {
            StaticExpenseViewModel expense = new(
                new StaticExpense { ColorIndex = colorIndex, SortOrder = sortOrder }, _categories, CreateLinks([], []), this, dialogs);

            return await dialogs.EditNewStaticExpenseAsync(expense) ? expense : null;
        }

        //   ---   Private Methods   ---

        private PaymentLinksViewModel CreateLinks(IEnumerable<StaticExpenseLink> links, Dictionary<Guid, string> beneficiaries)
            => new(
                links,
                beneficiaries,
                id => RunDatabaseOperationAsync(() => PaymentLinkStore.DeleteAsync<StaticExpenseLink>(id)));
    }
}
