using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Formatting;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a month with its variable expenses.
    /// </summary>
    /// <remarks>
    /// This is a collection itself, as that is what a grouped list expects.
    /// </remarks>
    public sealed partial class VariableExpenseMonthViewModel(DateOnly month, VariableExpensesViewModel owner)
        : ObservableCollection<VariableExpenseViewModel>
    {
        //   ---   Properties   ---

        /// <summary>
        /// Gets the first day of the month.
        /// </summary>
        public DateOnly Month { get; } = month;

        public string Title { get; } = ExpenseDateFormatter.FormatMonth(month);

        /// <summary>
        /// Gets by how much all expenses of the month change the balance.
        /// </summary>
        public string Balance { get; private set; } = "";

        /// <summary>
        /// Gets the expenses of the month by category.
        /// </summary>
        public IReadOnlyList<BreakdownItem> Breakdown { get; private set; } = [];

        //   ---   Public Methods   ---

        /// <summary>
        /// Updates the values that are calculated from the expenses.
        /// </summary>
        public void UpdateTotals(IReadOnlyList<BreakdownItem> breakdown)
        {
            Balance = AmountFormatter.Format(-this.Sum(expense => expense.Expense.Amount));
            Breakdown = breakdown;

            OnPropertyChanged(new PropertyChangedEventArgs(nameof(Balance)));
            OnPropertyChanged(new PropertyChangedEventArgs(nameof(Breakdown)));
        }

        //   ---   Commands   ---

        [RelayCommand]
        private Task DeleteAsync() => owner.DeleteMonthAsync(this);
    }
}
