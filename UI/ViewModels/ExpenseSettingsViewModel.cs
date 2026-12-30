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

            Refresh();
            await RunDatabaseOperationAsync(() => ExpenseCategoryStore.DeleteAsync(category.Id));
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
            Refresh();
        }

        protected override async Task<Action> LoadAsync()
        {
            List<ExpenseCategory> categories = await ExpenseCategoryStore.LoadAsync();

            return () =>
            {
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

        private void Refresh()
        {
            AddCommand.NotifyCanExecuteChanged();

            foreach (ExpenseCategoryViewModel category in Categories)
                category.NotifyPositionChanged();
        }
    }
}
