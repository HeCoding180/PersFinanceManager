using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Row of the table of variable expenses.
    /// </summary>
    public sealed partial class VariableExpenseView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(VariableExpenseViewModel), typeof(VariableExpenseView), new PropertyMetadata(null));

        public VariableExpenseView()
        {
            InitializeComponent();
        }

        public VariableExpenseViewModel? ViewModel
        {
            get => (VariableExpenseViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }
    }
}
