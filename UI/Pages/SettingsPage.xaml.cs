using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.Pages.Settings;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace PersFinanceManager.UI.Pages
{
    /// <summary>
    /// Shows the settings categories. The settings themselves are on the pages in the <c>Settings</c> folder.
    /// </summary>
    public sealed partial class SettingsPage : Page
    {
        public SettingsPage()
        {
            InitializeComponent();
        }

        private void GeneralCard_Opened(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(GeneralSettingsPage));
        }

        private void ExpensesCard_Opened(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(ExpenseSettingsPage));
        }

        private void StorageCard_Opened(object sender, RoutedEventArgs e)
        {
            Frame.Navigate(typeof(StorageSettingsPage));
        }
    }
}
