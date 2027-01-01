using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.Controls;
using PersFinanceManager.UI.Pages;
using PersFinanceManager.UI.ViewModels;

// To learn more about WinUI, the WinUI project structure,
// and more about our project templates, see: http://aka.ms/winui-project-info.

namespace PersFinanceManager.UI.Windows
{
    public sealed partial class MainWindow : Window
    {
        public MainViewModel ViewModel { get; } = new();

        public MainWindow()
        {
            InitializeComponent();

            // Use the localized title bar text for the window title (task bar, Alt+Tab) as well.
            Title = AppTitleBar.Title;

            ExtendsContentIntoTitleBar = true;
            SetTitleBar(AppTitleBar);
            AppWindow.TitleBar.PreferredHeightOption = TitleBarHeightOption.Tall;
            AppWindow.SetIcon("Assets/AppIcon.ico");
        }

        /// <summary>
        /// Applies a number that is still being typed, so it isn't lost when the window is closed.
        /// </summary>
        public void CommitInput()
        {
            if (Content?.XamlRoot is { } root)
                NumberBoxInput.Commit(root);
        }

        private void TitleBar_PaneToggleRequested(TitleBar sender, object args)
        {
            NavView.IsPaneOpen = !NavView.IsPaneOpen;
        }

        private void TitleBar_BackRequested(TitleBar sender, object args)
        {
            NavFrame.GoBack();
        }

        private void NavView_SelectionChanged(NavigationView sender, NavigationViewSelectionChangedEventArgs args)
        {
            if (args.IsSettingsSelected)
            {
                NavFrame.Navigate(typeof(SettingsPage));
            }
            else if (args.SelectedItem is NavigationViewItem item)
            {
                switch (item.Tag)
                {
                    case "Dashboard":
                        NavFrame.Navigate(typeof(DashboardPage));
                        break;
                    case "IncomeStreams":
                        NavFrame.Navigate(typeof(IncomeStreamsPage));
                        break;
                    case "Expenses":
                        NavFrame.Navigate(typeof(ExpensesPage));
                        break;
                    case "Savings":
                        NavFrame.Navigate(typeof(SavingsPage));
                        break;
                    case "Investing":
                        NavFrame.Navigate(typeof(InvestingPage));
                        break;
                    default:
                        throw new InvalidOperationException($"Unknown navigation item tag: {item.Tag}");
                }
            }
        }
    }
}
