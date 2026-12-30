using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Dialog for editing a beneficiary with its category and rules.
    /// </summary>
    public sealed partial class BeneficiaryEditorDialog : ContentDialog
    {
        public BeneficiaryEditorViewModel ViewModel { get; }

        public BeneficiaryEditorDialog(BeneficiaryEditorViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();

            PrimaryButtonText = ResourceManager.GetGenericString("Save");
            CloseButtonText = ResourceManager.GetGenericString("Cancel");
        }
    }
}
