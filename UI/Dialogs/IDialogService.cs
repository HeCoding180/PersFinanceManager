using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Lets the view models ask the user for input without knowing the UI.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// Lets the user configure a new income stream.
        /// </summary>
        /// <returns><see langword="true"/> if the income stream should be added.</returns>
        Task<bool> EditNewIncomeStreamAsync(IncomeStreamViewModel stream);

        /// <summary>
        /// Lets the user configure a new deduction.
        /// </summary>
        /// <returns><see langword="true"/> if the deduction should be added.</returns>
        Task<bool> EditNewDeductionAsync(DeductionViewModel deduction);

        /// <summary>
        /// Lets the user configure a new static expense.
        /// </summary>
        /// <returns><see langword="true"/> if the expense should be added.</returns>
        Task<bool> EditNewStaticExpenseAsync(StaticExpenseViewModel expense);

        /// <summary>
        /// Lets the user configure a new or existing expense category.
        /// </summary>
        /// <returns><see langword="true"/> if the changes should be saved.</returns>
        Task<bool> EditExpenseCategoryAsync(ExpenseCategoryEditorViewModel category);

        /// <summary>
        /// Asks for a new name.
        /// </summary>
        /// <returns>The new name, or <see langword="null"/> if the user canceled.</returns>
        Task<string?> RenameAsync(string currentName);

        /// <summary>
        /// Asks whether an income stream should be deleted.
        /// </summary>
        /// <returns><see langword="true"/> if the user confirmed.</returns>
        Task<bool> ConfirmDeleteIncomeStreamAsync(string name);

        /// <summary>
        /// Asks whether a static expense should be deleted.
        /// </summary>
        /// <returns><see langword="true"/> if the user confirmed.</returns>
        Task<bool> ConfirmDeleteStaticExpenseAsync(string name);

        /// <summary>
        /// Asks whether an expense category should be deleted.
        /// </summary>
        /// <returns><see langword="true"/> if the user confirmed.</returns>
        Task<bool> ConfirmDeleteExpenseCategoryAsync(string name);
    }
}
