using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Displays the name of a recurring income or expense and its options.
    /// </summary>
    public sealed partial class RecurringItemHeader : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(RecurringItemViewModel), typeof(RecurringItemHeader), new PropertyMetadata(null));

        public static readonly DependencyProperty IsBalanceVisibleProperty = DependencyProperty.Register(
            nameof(IsBalanceVisible), typeof(bool), typeof(RecurringItemHeader), new PropertyMetadata(false));

        public RecurringItemHeader()
        {
            InitializeComponent();
        }

        public RecurringItemViewModel? ViewModel
        {
            get => (RecurringItemViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        /// <summary>
        /// Gets or sets whether the monthly and yearly amounts are displayed next to the name.
        /// </summary>
        public bool IsBalanceVisible
        {
            get => (bool)GetValue(IsBalanceVisibleProperty);
            set => SetValue(IsBalanceVisibleProperty, value);
        }
    }
}
