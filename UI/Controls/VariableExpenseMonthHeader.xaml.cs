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

        /// <summary>
        /// Raised with the id of the part of the breakdown when the user turns its filter on or off.
        /// </summary>
        public event EventHandler<Guid>? FilterToggled;

        public VariableExpenseMonthViewModel? ViewModel
        {
            get => (VariableExpenseMonthViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        private void BreakdownBar_SectionClicked(object? sender, Guid id) => FilterToggled?.Invoke(this, id);

        private void ClearFilterButton_Click(object sender, RoutedEventArgs e)
        {
            if (ViewModel is { IsFiltered: true } month)
                FilterToggled?.Invoke(this, month.FilterId);
        }
    }
}
