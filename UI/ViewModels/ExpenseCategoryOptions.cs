using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// The expense categories the user can choose from. The first entry stands for no category.
    /// </summary>
    public sealed partial class ExpenseCategoryOptions
    {
        private int _nextSortOrder;

        public ExpenseCategoryOptions(IEnumerable<ExpenseCategory> categories)
        {
            Items.Add(new ExpenseCategoryOption(null, ResourceManager.GetString("ExpenseCategoryOptions/None"), 0, ItemIcon.None));

            foreach (ExpenseCategory category in categories)
                Add(category);
        }

        public ObservableCollection<ExpenseCategoryOption> Items { get; } = [];

        public void Add(ExpenseCategory category)
        {
            Items.Add(new ExpenseCategoryOption(category.Id, category.Name, category.ColorIndex, category.Icon));
            _nextSortOrder = category.SortOrder + 1;
        }

        /// <summary>
        /// Creates a category that can be added at the end.
        /// </summary>
        public ExpenseCategory CreateNew()
            => new()
            {
                ColorIndex = ColorSelector.GetNextColorIndex(
                    Items.Where(option => option.HasColor).Select(option => option.ColorIndex)),
                SortOrder = _nextSortOrder
            };

        /// <summary>
        /// Gets the index of a category in <see cref="Items"/>. Unknown categories are treated as no category.
        /// </summary>
        public int GetIndex(Guid? id)
            => Math.Max(0, Items.ToList().FindIndex(option => option.Id == id));

        /// <summary>
        /// Gets the id of the category at an index of <see cref="Items"/>, or <see langword="null"/> for no category.
        /// </summary>
        public Guid? GetId(int index) => Items.ElementAtOrDefault(index)?.Id;
    }
}
