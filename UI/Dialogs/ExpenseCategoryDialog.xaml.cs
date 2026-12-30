using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Dialog for configuring a new or existing expense category.
    /// </summary>
    public sealed partial class ExpenseCategoryDialog : ContentDialog
    {
        public ExpenseCategoryEditorViewModel ViewModel { get; }

        public ExpenseCategoryDialog(ExpenseCategoryEditorViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();

            Title = ResourceManager.GetString(viewModel.IsNew ? "ExpenseCategoryDialog/NewTitle" : "ExpenseCategoryDialog/EditTitle");
            PrimaryButtonText = ResourceManager.GetGenericString(viewModel.IsNew ? "Add" : "Save");
            CloseButtonText = ResourceManager.GetGenericString("Cancel");
        }
    }
}
