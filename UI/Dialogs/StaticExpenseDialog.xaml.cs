using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Dialog for configuring a new static expense.
    /// </summary>
    /// <remarks>
    /// There is no default button, as pressing enter would close the dialog before a number box applies its value.
    /// </remarks>
    public sealed partial class StaticExpenseDialog : ContentDialog
    {
        public StaticExpenseViewModel ViewModel { get; }

        public StaticExpenseDialog(StaticExpenseViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();

            PrimaryButtonText = ResourceManager.GetGenericString("Add");
            CloseButtonText = ResourceManager.GetGenericString("Cancel");
        }
    }
}
