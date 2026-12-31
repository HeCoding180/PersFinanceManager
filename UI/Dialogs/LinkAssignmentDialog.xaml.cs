using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Dialog for linking variable expenses to a static one or a saving.
    /// </summary>
    public sealed partial class LinkAssignmentDialog : ContentDialog
    {
        public LinkAssignmentViewModel ViewModel { get; }

        public LinkAssignmentDialog(LinkAssignmentViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();

            PrimaryButtonText = ResourceManager.GetGenericString("Save");
            CloseButtonText = ResourceManager.GetGenericString("Cancel");
        }
    }
}
