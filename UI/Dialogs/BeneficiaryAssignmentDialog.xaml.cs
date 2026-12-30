using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Dialog for assigning a beneficiary to all variable expenses with a similar description.
    /// </summary>
    public sealed partial class BeneficiaryAssignmentDialog : ContentDialog
    {
        public BeneficiaryAssignmentViewModel ViewModel { get; }

        public BeneficiaryAssignmentDialog(BeneficiaryAssignmentViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();

            PrimaryButtonText = ResourceManager.GetGenericString("Save");
            CloseButtonText = ResourceManager.GetGenericString("Cancel");
        }
    }
}
