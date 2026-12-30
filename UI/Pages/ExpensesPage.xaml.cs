using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Pages
{
    /// <summary>
    /// Lets the user manage the expenses.
    /// </summary>
    public sealed partial class ExpensesPage : Page
    {
        public StaticExpensesViewModel ViewModel { get; }

        public ExpensesPage()
        {
            ViewModel = new StaticExpensesViewModel(new DialogService(this));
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
