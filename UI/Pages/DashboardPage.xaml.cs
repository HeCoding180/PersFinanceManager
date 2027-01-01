using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using PersFinanceManager.Models.Dashboard;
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

        private void PathBar_ItemClicked(BreadcrumbBar sender, BreadcrumbBarItemClickedEventArgs args)
        {
            if (args.Item is DashboardPathItem item)
                ViewModel.Focus(item.Focus);
        }

        private void SankeyChart_NodeClicked(object? sender, BudgetNode node) => ViewModel.Open(node);
    }
}
