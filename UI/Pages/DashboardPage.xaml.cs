using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Pages
{
    /// <summary>
    /// Shows what the income is used for.
    /// </summary>
    public sealed partial class DashboardPage : Page
    {
        public DashboardViewModel ViewModel { get; } = new();

        public DashboardPage()
        {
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
    }
}
