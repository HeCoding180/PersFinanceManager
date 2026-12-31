using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Displays the dialogs of a page.
    /// </summary>
    /// <param name="page">The page the dialogs belong to.</param>
    internal sealed class DialogService(Page page) : IDialogService
    {
        /// <summary>
        /// Shared by all pages, as only one <see cref="ContentDialog"/> can be displayed in the window.
        /// </summary>
        private static readonly Stack<OpenDialog> _openDialogs = [];

        //   ---   Public Methods   ---

        public async Task WaitForClosingAsync()
        {
            while (_openDialogs.TryPeek(out OpenDialog? dialog) && dialog.IsClosing)
                await dialog.Closed;
        }

        public async Task<bool> EditNewIncomeStreamAsync(IncomeStreamViewModel stream)
            => await ShowAsync(new IncomeStreamDialog(stream)) == ContentDialogResult.Primary;

        public async Task<bool> EditNewDeductionAsync(DeductionViewModel deduction)
            => await ShowAsync(new DeductionDialog(deduction)) == ContentDialogResult.Primary;

        public async Task<bool> EditNewStaticExpenseAsync(StaticExpenseViewModel expense)
            => await ShowAsync(new StaticExpenseDialog(expense)) == ContentDialogResult.Primary;

        public async Task<bool> EditNewSavingAsync(SavingViewModel saving)
            => await ShowAsync(new SavingDialog(saving)) == ContentDialogResult.Primary;

        public async Task<bool> EditExpenseCategoryAsync(ExpenseCategoryEditorViewModel category)
            => await ShowAsync(new ExpenseCategoryDialog(category)) == ContentDialogResult.Primary;

        public async Task<string?> PickCsvFileAsync()
        {
            FileOpenPicker picker = new(page.XamlRoot.ContentIslandEnvironment.AppWindowId);
            picker.FileTypeFilter.Add(".csv");
            picker.FileTypeFilter.Add(".txt");

            return (await picker.PickSingleFileAsync())?.Path;
        }

        public async Task<bool> ImportCsvAsync(CsvImportViewModel import)
            => await ShowAsync(new CsvImportDialog(import)) == ContentDialogResult.Primary;

        public async Task<bool> AssignCategoryAsync(CategoryAssignmentViewModel assignment)
            => await ShowAsync(new CategoryAssignmentDialog(assignment)) == ContentDialogResult.Primary;

        public async Task<bool> AssignBeneficiaryAsync(BeneficiaryAssignmentViewModel assignment)
            => await ShowAsync(new BeneficiaryAssignmentDialog(assignment)) == ContentDialogResult.Primary;

        public async Task<bool> AssignLinkAsync(LinkAssignmentViewModel assignment)
            => await ShowAsync(new LinkAssignmentDialog(assignment)) == ContentDialogResult.Primary;

        public async Task<bool> EditBeneficiaryAsync(BeneficiaryEditorViewModel beneficiary)
            => await ShowAsync(new BeneficiaryEditorDialog(beneficiary)) == ContentDialogResult.Primary;

        public Task<bool> ConfirmDeleteBeneficiaryRulesAsync(string name)
            => ConfirmDeleteAsync("DeleteBeneficiaryRulesDialog", name);

        public async Task<string?> RenameAsync(string currentName)
        {
            RenameDialog dialog = new(currentName);
            return await ShowAsync(dialog) == ContentDialogResult.Primary ? dialog.NewName : null;
        }

        public Task<bool> ConfirmDeleteIncomeStreamAsync(string name)
            => ConfirmDeleteAsync("DeleteIncomeStreamDialog", name);

        public Task<bool> ConfirmDeleteStaticExpenseAsync(string name)
            => ConfirmDeleteAsync("DeleteStaticExpenseDialog", name);

        public Task<bool> ConfirmDeleteVariableExpenseAsync(string name)
            => ConfirmDeleteAsync("DeleteVariableExpenseDialog", name);

        public Task<bool> ConfirmDeleteExpenseMonthAsync(string month)
            => ConfirmDeleteAsync("DeleteExpenseMonthDialog", month);

        public Task<bool> ConfirmDeleteSavingAsync(string name)
            => ConfirmDeleteAsync("DeleteSavingDialog", name);

        public Task<bool> ConfirmDeleteExpenseCategoryAsync(string name)
            => ConfirmDeleteAsync("DeleteExpenseCategoryDialog", name);

        //   ---   Private Methods   ---

        /// <param name="resourceName">Name of the dialog in the resource file, which contains its title and message.</param>
        /// <param name="itemName">Name of the item to delete.</param>
        private async Task<bool> ConfirmDeleteAsync(string resourceName, string itemName)
        {
            ContentDialog dialog = new()
            {
                Style = (Style)Application.Current.Resources["DefaultContentDialogStyle"],
                Title = ResourceManager.GetString($"{resourceName}/Title"),
                Content = new TextBlock
                {
                    Text = string.Format(ResourceManager.GetString($"{resourceName}/Message"), itemName),
                    TextWrapping = TextWrapping.Wrap
                },
                PrimaryButtonText = ResourceManager.GetGenericString("Delete"),
                CloseButtonText = ResourceManager.GetGenericString("Cancel"),
                DefaultButton = ContentDialogButton.Close
            };

            return await ShowAsync(dialog) == ContentDialogResult.Primary;
        }

        /// <remarks>
        /// Only one <see cref="ContentDialog"/> can be displayed at a time.
        /// If there already is one, it is hidden until the new one is closed and open again when this method returns.
        /// </remarks>
        private async Task<ContentDialogResult> ShowAsync(ContentDialog dialog)
        {
            // The user can already click something else while a dialog is disappearing.
            await WaitForClosingAsync();

            // The page could have been left in the meantime.
            if (page.XamlRoot is not XamlRoot xamlRoot)
                return ContentDialogResult.None;

            dialog.XamlRoot = xamlRoot;

            _openDialogs.TryPeek(out OpenDialog? parent);
            OpenDialog openDialog = new(dialog);
            _openDialogs.Push(openDialog);

            try
            {
                if (parent is not null)
                    await parent.SuspendAsync();

                return await openDialog.ShowAsync();
            }
            finally
            {
                _openDialogs.Pop();

                if (parent is not null)
                    await parent.ResumeAsync();

                openDialog.SetClosed();
            }
        }
    }
}
