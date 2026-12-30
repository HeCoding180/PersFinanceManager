using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a row in the table of variable expenses.
    /// </summary>
    public sealed partial class VariableExpenseViewModel(
        VariableExpense expense, string beneficiary, VariableExpensesViewModel owner) : ObservableObject
    {
        //   ---   Properties   ---

        /// <summary>
        /// Gets or sets the displayed expense. Only the category can change.
        /// </summary>
        public VariableExpense Expense { get; set; } = expense;

        public string Beneficiary { get; } = beneficiary;

        public string Description => Expense.Description;

        /// <summary>
        /// Gets the complete description, as it may not fit into the table, or <see langword="null"/> if there is none.
        /// </summary>
        public string? DescriptionToolTip => Description.Length > 0 ? Description : null;

        public string Date => ExpenseDateFormatter.Format(Expense.Date, Expense.Time);

        /// <summary>
        /// Gets by how much the expense changes the balance.
        /// </summary>
        public string Balance => AmountFormatter.Format(-Expense.Amount);

        [ObservableProperty]
        public partial string CategoryName { get; private set; } = "";

        [ObservableProperty]
        public partial int ColorIndex { get; private set; } = BreakdownItem.NO_COLOR_INDEX;

        //   ---   Public Methods   ---

        /// <summary>
        /// Updates the displayed category.
        /// </summary>
        public void UpdateCategory(ExpenseCategoryOption category)
        {
            CategoryName = category.Name;
            ColorIndex = category.HasColor ? category.ColorIndex : BreakdownItem.NO_COLOR_INDEX;
        }

        //   ---   Commands   ---

        [RelayCommand]
        private Task EditCategoryAsync() => owner.EditCategoryAsync(this);

        [RelayCommand]
        private Task DeleteAsync() => owner.DeleteAsync(this);
    }
}
