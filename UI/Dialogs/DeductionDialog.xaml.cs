using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Dialog for configuring a new deduction.
    /// </summary>
    /// <remarks>
    /// There is no default button, as pressing enter would close the dialog before a number box applies its value.
    /// </remarks>
    public sealed partial class DeductionDialog : ContentDialog
    {
        public DeductionViewModel ViewModel { get; }

        public DeductionDialog(DeductionViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();

            PrimaryButtonText = ResourceManager.GetGenericString("Add");
            CloseButtonText = ResourceManager.GetGenericString("Cancel");
        }
    }
}
