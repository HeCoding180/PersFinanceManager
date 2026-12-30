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

        //   ---   Protected Methods   ---

        protected override async Task<IReadOnlyList<RecurringItemViewModel>> LoadItemsAsync()
        {
            ExpenseCategoryOptions categories = new(await ExpenseCategoryStore.LoadAsync());
            List<StaticExpense> expenses = await StaticExpenseStore.LoadAsync();

            _categories = categories;
            return expenses.ConvertAll(expense => new StaticExpenseViewModel(expense, categories, this, dialogs));
        }

        protected override Task SaveItemsAsync(params RecurringItemViewModel[] items)
            => StaticExpenseStore.SaveAsync([.. items.Cast<StaticExpenseViewModel>().Select(item => item.ToModel())]);

        protected override Task DeleteItemAsync(Guid id) => StaticExpenseStore.DeleteAsync(id);

        protected override async Task<RecurringItemViewModel?> CreateItemAsync(int colorIndex, int sortOrder)
        {
            StaticExpenseViewModel expense = new(
                new StaticExpense { ColorIndex = colorIndex, SortOrder = sortOrder }, _categories, this, dialogs);

            return await dialogs.EditNewStaticExpenseAsync(expense) ? expense : null;
        }
    }
}
