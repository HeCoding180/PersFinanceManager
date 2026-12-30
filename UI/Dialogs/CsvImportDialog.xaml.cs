using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Dialog for importing expenses from a CSV file.
    /// </summary>
    /// <remarks>
    /// There is no default button, as pressing enter would close the dialog before a number box applies its value.
    /// </remarks>
    public sealed partial class CsvImportDialog : ContentDialog
    {
        public CsvImportViewModel ViewModel { get; }

        public CsvImportDialog(CsvImportViewModel viewModel)
        {
            ViewModel = viewModel;
            InitializeComponent();

            HeaderRowBox.Maximum = CsvImportViewModel.MAXIMUM_HEADER_ROW;
            PrimaryButtonText = ResourceManager.GetGenericString("Import");
            CloseButtonText = ResourceManager.GetGenericString("Cancel");
        }
    }
}
