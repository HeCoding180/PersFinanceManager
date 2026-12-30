using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Displays an income stream with its name, options and editable values.
    /// </summary>
    public sealed partial class IncomeStreamView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(IncomeStreamViewModel), typeof(IncomeStreamView), new PropertyMetadata(null));

        public IncomeStreamView()
        {
            InitializeComponent();
        }

        public IncomeStreamViewModel? ViewModel
        {
            get => (IncomeStreamViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }
    }
}
