using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Displays the total and breakdown of a month above its variable expenses.
    /// </summary>
    public sealed partial class VariableExpenseMonthHeader : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(VariableExpenseMonthViewModel), typeof(VariableExpenseMonthHeader), new PropertyMetadata(null));

        public VariableExpenseMonthHeader()
        {
            InitializeComponent();
        }

        public VariableExpenseMonthViewModel? ViewModel
        {
            get => (VariableExpenseMonthViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        private void BreakdownBar_SectionClicked(object? sender, Guid id) => ViewModel?.ToggleFilter(id);
    }
}
