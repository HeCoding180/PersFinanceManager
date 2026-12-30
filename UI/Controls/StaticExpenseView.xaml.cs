using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Displays a static expense with its name, options and editable values.
    /// </summary>
    public sealed partial class StaticExpenseView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(StaticExpenseViewModel), typeof(StaticExpenseView), new PropertyMetadata(null));

        public StaticExpenseView()
        {
            InitializeComponent();
        }

        public StaticExpenseViewModel? ViewModel
        {
            get => (StaticExpenseViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }
    }
}
