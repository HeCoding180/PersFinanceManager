using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Pages.Settings
{
    /// <summary>
    /// Settings defining where the data is stored.
    /// </summary>
    public sealed partial class StorageSettingsPage : Page
    {
        public StorageSettingsViewModel ViewModel { get; } = new();

        public string[] Breadcrumbs { get; } =
        [
            ResourceManager.GetString("SettingsPage/TitleText/Text"),
            ResourceManager.GetString("SettingsPage/StorageCard/Header")
        ];

        public StorageSettingsPage()
        {
            InitializeComponent();
        }

        private void BreadcrumbBar_ItemClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args)
        {
            // This page is only opened from the settings page, so that is always the previous page.
            if (args.Index == 0)
                Frame.GoBack();
        }
    }
}
