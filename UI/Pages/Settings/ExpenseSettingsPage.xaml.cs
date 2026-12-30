using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Pages.Settings
{
    /// <summary>
    /// Settings for the expenses, including the categories.
    /// </summary>
    public sealed partial class ExpenseSettingsPage : Page
    {
        public ExpenseSettingsViewModel ViewModel { get; }

        public string[] Breadcrumbs { get; } =
        [
            ResourceManager.GetString("SettingsPage/TitleText/Text"),
            ResourceManager.GetString("SettingsPage/ExpensesCard/Header")
        ];

        public ExpenseSettingsPage()
        {
            ViewModel = new ExpenseSettingsViewModel(new DialogService(this));
            InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await ViewModel.ActivateAsync();
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            ViewModel.Deactivate();
        }

        private void BreadcrumbBar_ItemClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args)
        {
            // This page is only opened from the settings page, so that is always the previous page.
            if (args.Index == 0)
                Frame.GoBack();
        }
    }
}
