using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Displays the average of the variable expenses, followed by a table for every month.
    /// </summary>
    public sealed partial class VariableExpensesView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(VariableExpensesViewModel), typeof(VariableExpensesView),
            new PropertyMetadata(null, (sender, _) => ((VariableExpensesView)sender).UpdateSource()));

        public VariableExpensesView()
        {
            InitializeComponent();
        }

        public VariableExpensesViewModel? ViewModel
        {
            get => (VariableExpensesViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        private void UpdateSource() => MonthsSource.Source = ViewModel?.Months;
    }
}
