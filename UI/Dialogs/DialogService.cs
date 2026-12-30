using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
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
        private readonly Stack<OpenDialog> _openDialogs = [];

        //   ---   Public Methods   ---

        public async Task<bool> EditNewIncomeStreamAsync(IncomeStreamViewModel stream)
            => await ShowAsync(new IncomeStreamDialog(stream)) == ContentDialogResult.Primary;

        public async Task<bool> EditNewDeductionAsync(DeductionViewModel deduction)
            => await ShowAsync(new DeductionDialog(deduction)) == ContentDialogResult.Primary;

        public async Task<string?> RenameAsync(string currentName)
        {
            RenameDialog dialog = new(currentName);
            return await ShowAsync(dialog) == ContentDialogResult.Primary ? dialog.NewName : null;
        }

        public async Task<bool> ConfirmDeleteIncomeStreamAsync(string name)
        {
            ContentDialog dialog = new()
            {
                Style = (Style)Application.Current.Resources["DefaultContentDialogStyle"],
                Title = ResourceManager.GetString("DeleteIncomeStreamDialog/Title"),
                Content = new TextBlock
                {
                    Text = string.Format(ResourceManager.GetString("DeleteIncomeStreamDialog/Message"), name),
                    TextWrapping = TextWrapping.Wrap
                },
                PrimaryButtonText = ResourceManager.GetGenericString("Delete"),
                CloseButtonText = ResourceManager.GetGenericString("Cancel"),
                DefaultButton = ContentDialogButton.Close
            };

            return await ShowAsync(dialog) == ContentDialogResult.Primary;
        }

        //   ---   Private Methods   ---

        /// <remarks>
        /// Only one <see cref="ContentDialog"/> can be displayed at a time.
        /// If there already is one, it is hidden until the new one is closed.
        /// </remarks>
        private async Task<ContentDialogResult> ShowAsync(ContentDialog dialog)
        {
            dialog.XamlRoot = page.XamlRoot;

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
                parent?.Resume();
            }
        }
    }
}
