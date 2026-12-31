using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Lists the linked payments of an item.
    /// </summary>
    public sealed partial class PaymentLinksView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(PaymentLinksViewModel), typeof(PaymentLinksView), new PropertyMetadata(null));

        public PaymentLinksView()
        {
            InitializeComponent();
        }

        public PaymentLinksViewModel? ViewModel
        {
            get => (PaymentLinksViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }
    }
}
