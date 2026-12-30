using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Navigation;
using PersFinanceManager.UI.Controls;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Pages
{
    /// <summary>
    /// Shows the personal data all calculations are based on.
    /// </summary>
    public sealed partial class PersonalDataPage : Page
    {
        public IncomeStreamsViewModel IncomeStreams { get; }

        public PersonalDataPage()
        {
            IncomeStreams = new IncomeStreamsViewModel(new DialogService(this));
            InitializeComponent();
        }

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await IncomeStreams.ActivateAsync();
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            IncomeStreams.Deactivate();
        }

        private void Page_Loaded(object sender, RoutedEventArgs e)
            => StickyHeader.Attach(PageScrollViewer, IncomeStreamsCard, IncomeStreamsHeader);
    }
}
