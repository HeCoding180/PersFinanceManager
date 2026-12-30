using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Lets the user edit everything except the name of a static expense.
    /// </summary>
    public sealed partial class StaticExpenseEditor : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(StaticExpenseViewModel), typeof(StaticExpenseEditor), new PropertyMetadata(null));

        public StaticExpenseEditor()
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
