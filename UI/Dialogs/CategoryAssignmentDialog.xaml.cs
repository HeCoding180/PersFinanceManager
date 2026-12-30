using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Dialog for selecting the category of a variable expense or its beneficiary.
    /// </summary>
    public sealed partial class CategoryAssignmentDialog : ContentDialog
    {
        public CategoryAssignmentViewModel ViewModel { get; }

        public CategoryAssignmentDialog(CategoryAssignmentViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();

            PrimaryButtonText = ResourceManager.GetGenericString("Save");
            CloseButtonText = ResourceManager.GetGenericString("Cancel");
        }
    }
}
