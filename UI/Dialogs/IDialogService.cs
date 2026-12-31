using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Lets the view models ask the user for input without knowing the UI.
    /// </summary>
    public interface IDialogService
    {
        /// <summary>
        /// Waits until a dialog that the user just closed has disappeared and its changes were applied.
        /// Has to be called before using values the previous dialog could have changed.
        /// </summary>
        Task WaitForClosingAsync();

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
        /// Lets the user configure a new saving.
        /// </summary>
        /// <returns><see langword="true"/> if the saving should be added.</returns>
        Task<bool> EditNewSavingAsync(SavingViewModel saving);

        /// <summary>
        /// Lets the user configure a new or existing expense category.
        /// </summary>
        /// <returns><see langword="true"/> if the changes should be saved.</returns>
        Task<bool> EditExpenseCategoryAsync(ExpenseCategoryEditorViewModel category);

        /// <summary>
        /// Lets the user select a CSV file.
        /// </summary>
        /// <returns>The path of the file, or <see langword="null"/> if the user canceled.</returns>
        Task<string?> PickCsvFileAsync();

        /// <summary>
        /// Lets the user configure what is imported from a CSV file.
        /// </summary>
        /// <returns><see langword="true"/> if the expenses should be imported.</returns>
        Task<bool> ImportCsvAsync(CsvImportViewModel import);

        /// <summary>
        /// Lets the user select the category of a variable expense or its beneficiary.
        /// </summary>
        /// <returns><see langword="true"/> if the category should be saved.</returns>
        Task<bool> AssignCategoryAsync(CategoryAssignmentViewModel assignment);

        /// <summary>
        /// Lets the user edit a beneficiary and its rules.
        /// </summary>
        /// <returns><see langword="true"/> if the changes should be saved.</returns>
        Task<bool> EditBeneficiaryAsync(BeneficiaryEditorViewModel beneficiary);

        /// <summary>
        /// Asks whether all rules of a beneficiary should be deleted.
        /// </summary>
        /// <returns><see langword="true"/> if the user confirmed.</returns>
        Task<bool> ConfirmDeleteBeneficiaryRulesAsync(string name);

        /// <summary>
        /// Lets the user link variable expenses to a static one.
        /// </summary>
        /// <returns><see langword="true"/> if the link should be saved.</returns>
        Task<bool> AssignLinkAsync(LinkAssignmentViewModel assignment);

        /// <summary>
        /// Lets the user assign a beneficiary to descriptions.
        /// </summary>
        /// <returns><see langword="true"/> if the beneficiary should be saved.</returns>
        Task<bool> AssignBeneficiaryAsync(BeneficiaryAssignmentViewModel assignment);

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
        /// Asks whether a variable expense should be deleted.
        /// </summary>
        /// <returns><see langword="true"/> if the user confirmed.</returns>
        Task<bool> ConfirmDeleteVariableExpenseAsync(string name);

        /// <summary>
        /// Asks whether all variable expenses of a month should be deleted.
        /// </summary>
        /// <returns><see langword="true"/> if the user confirmed.</returns>
        Task<bool> ConfirmDeleteExpenseMonthAsync(string month);

        /// <summary>
        /// Asks whether a saving should be deleted.
        /// </summary>
        /// <returns><see langword="true"/> if the user confirmed.</returns>
        Task<bool> ConfirmDeleteSavingAsync(string name);

        /// <summary>
        /// Asks whether an expense category should be deleted.
        /// </summary>
        /// <returns><see langword="true"/> if the user confirmed.</returns>
        Task<bool> ConfirmDeleteExpenseCategoryAsync(string name);
    }
}
