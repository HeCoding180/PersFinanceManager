using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Lets the user edit everything except the name of an income stream.
    /// </summary>
    public sealed partial class IncomeStreamEditor : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(IncomeStreamViewModel), typeof(IncomeStreamEditor), new PropertyMetadata(null));

        public IncomeStreamEditor()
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
