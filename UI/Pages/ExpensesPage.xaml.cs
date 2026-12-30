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
        public ExpensesViewModel ViewModel { get; }

        public ExpensesPage()
        {
            ViewModel = new ExpensesViewModel(new DialogService(this));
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

        private async void SectionBar_SelectionChanged(SelectorBar sender, SelectorBarSelectionChangedEventArgs args)
            => await ViewModel.SelectAsync(
                sender.SelectedItem == VariableItem ? ExpenseSection.Variable : ExpenseSection.Static);
    }
}
