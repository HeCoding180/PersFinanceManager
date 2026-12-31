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
        VariableExpense expense, VariableExpensesViewModel owner) : ObservableObject
    {
        //   ---   Properties   ---

        /// <summary>
        /// Gets or sets the displayed expense. Only the category and the own beneficiary can change.
        /// </summary>
        public VariableExpense Expense { get; set; } = expense;

        /// <summary>
        /// Gets the name of the beneficiary. Empty if it is not known.
        /// </summary>
        [ObservableProperty]
        public partial string Beneficiary { get; private set; } = "";

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(DescriptionToolTip))]
        public partial string Description { get; private set; } = "";

        /// <summary>
        /// Gets the complete description, as it may not fit into the table, or <see langword="null"/> if there is none.
        /// </summary>
        public string? DescriptionToolTip => Description.Length > 0 ? Description : null;

        public string Date => ExpenseDateFormatter.Format(Expense.Date, Expense.Time);

        /// <summary>
        /// Gets by how much the expense changes the balance.
        /// </summary>
        public string Balance => AmountFormatter.Format(-Expense.Amount);

        /// <summary>
        /// Gets the id of the part of the breakdown that contains the expense.
        /// </summary>
        public Guid BreakdownId { get; private set; } = ExpenseBreakdown.UncategorizedId;

        [ObservableProperty]
        public partial string CategoryName { get; private set; } = "";

        [ObservableProperty]
        public partial int ColorIndex { get; private set; } = BreakdownItem.NO_COLOR_INDEX;

        [ObservableProperty]
        public partial ItemIcon Icon { get; private set; }

        //   ---   Public Methods   ---

        /// <summary>
        /// Updates the displayed beneficiary.
        /// </summary>
        /// <param name="beneficiary">Name of the beneficiary. Empty if it is not known.</param>
        /// <param name="text">The text the beneficiary was assigned to.</param>
        public void UpdateBeneficiary(string beneficiary, string text)
        {
            Beneficiary = beneficiary;

            // The text can also be the imported beneficiary, which doesn't have to be displayed twice.
            Description = text == beneficiary ? Expense.Description : text;
        }

        /// <summary>
        /// Updates the displayed category.
        /// </summary>
        public void UpdateCategory(ExpenseCategoryOption category)
        {
            BreakdownId = category.Id ?? ExpenseBreakdown.UncategorizedId;
            CategoryName = category.Name;
            ColorIndex = category.HasColor ? category.ColorIndex : BreakdownItem.NO_COLOR_INDEX;
            Icon = category.Icon;
        }

        //   ---   Commands   ---

        [RelayCommand]
        private Task EditCategoryAsync() => owner.EditCategoryAsync(this);

        [RelayCommand]
        private Task SetBeneficiaryAsync() => owner.SetBeneficiaryAsync(this);

        [RelayCommand]
        private Task LinkToStaticExpenseAsync() => owner.LinkAsync(this, LinkTargetType.StaticExpense);

        [RelayCommand]
        private Task LinkToSavingAsync() => owner.LinkAsync(this, LinkTargetType.Saving);

        [RelayCommand]
        private Task CreateStaticExpenseAsync() => owner.CreateStaticExpenseAsync(this);

        [RelayCommand]
        private Task DeleteAsync() => owner.DeleteAsync(this);
    }
}
