using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Pages
{
    /// <summary>
    /// Lets the user manage the income streams.
    /// </summary>
    public sealed partial class IncomeStreamsPage : Page
    {
        public IncomeStreamsViewModel ViewModel { get; }

        public IncomeStreamsPage()
        {
            ViewModel = new IncomeStreamsViewModel(new DialogService(this));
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
