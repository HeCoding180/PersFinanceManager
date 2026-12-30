using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Displays a saving with its name, options and editable values.
    /// </summary>
    public sealed partial class SavingView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(SavingViewModel), typeof(SavingView), new PropertyMetadata(null));

        public SavingView()
        {
            InitializeComponent();
        }

        public SavingViewModel? ViewModel
        {
            get => (SavingViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }
    }
}
