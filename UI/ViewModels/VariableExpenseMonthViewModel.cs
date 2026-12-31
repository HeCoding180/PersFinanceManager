using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;
using System.Collections.ObjectModel;
using System.ComponentModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a month with its variable expenses.
    /// </summary>
    /// <remarks>
    /// This is a collection itself, as that is what a grouped list expects. It contains the displayed expenses,
    /// which are only the ones of a single category while the month is filtered.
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
        /// Gets all expenses of the month, including the ones that are hidden by the filter.
        /// </summary>
        public List<VariableExpenseViewModel> Expenses { get; } = [];

        /// <summary>
        /// Gets by how much all expenses of the month change the balance.
        /// </summary>
        public string Balance { get; private set; } = "";

        /// <summary>
        /// Gets the expenses of the month by category.
        /// </summary>
        public IReadOnlyList<BreakdownItem> Breakdown { get; private set; } = [];

        /// <summary>
        /// Gets a text with the number and total of the payments that are not displayed, as they belong to static expenses.
        /// Empty if there are none.
        /// </summary>
        public string LinkedPayments { get; private set; } = "";

        public bool HasLinkedPayments => LinkedPayments.Length > 0;

        /// <summary>
        /// Gets the id of the part of <see cref="Breakdown"/> whose expenses are displayed,
        /// or <see cref="Guid.Empty"/> if the month is not filtered.
        /// </summary>
        public Guid FilterId { get; private set; }

        public bool IsFiltered => FilterId != Guid.Empty;

        /// <summary>
        /// Gets a text that describes which expenses are displayed. Empty if the month is not filtered.
        /// </summary>
        public string FilterDescription { get; private set; } = "";

        //   ---   Public Methods   ---

        /// <summary>
        /// Updates the displayed expenses and the values that are calculated from all of them.
        /// </summary>
        /// <param name="breakdown">The expenses of the month by category.</param>
        /// <param name="linkedExpenses">The payments of the month that belong to static expenses.</param>
        public void UpdateTotals(IReadOnlyList<BreakdownItem> breakdown, IReadOnlyCollection<VariableExpense> linkedExpenses)
        {
            LinkedPayments = linkedExpenses.Count == 0
                ? ""
                : string.Format(
                    ResourceManager.GetString("VariableExpenseMonthHeader/LinkedPayments"),
                    linkedExpenses.Count,
                    AmountFormatter.Format(-linkedExpenses.Sum(expense => expense.Amount)));

            Balance = AmountFormatter.Format(-Expenses.Sum(expense => expense.Expense.Amount));
            Breakdown = breakdown;

            OnPropertyChanged(new PropertyChangedEventArgs(nameof(Balance)));
            OnPropertyChanged(new PropertyChangedEventArgs(nameof(Breakdown)));
            OnPropertyChanged(new PropertyChangedEventArgs(nameof(LinkedPayments)));
            OnPropertyChanged(new PropertyChangedEventArgs(nameof(HasLinkedPayments)));

            UpdateFilter(FilterId);
        }

        /// <summary>
        /// Only displays the expenses of a part of <see cref="Breakdown"/>, or all again if it is already selected.
        /// </summary>
        public void ToggleFilter(Guid id) => UpdateFilter(id == FilterId ? Guid.Empty : id);

        //   ---   Private Methods   ---

        private void UpdateFilter(Guid id)
        {
            // All expenses are displayed again once the last one of the category is gone, for example as it was moved.
            BreakdownItem? part = Breakdown.FirstOrDefault(item => item.Id == id);
            Guid filterId = part?.Id ?? Guid.Empty;
            bool isChanged = filterId != FilterId;

            if (isChanged)
                owner.OnFilterChanging(this);

            FilterId = filterId;

            List<VariableExpenseViewModel> displayed = part is null
                ? Expenses
                : Expenses.FindAll(expense => expense.BreakdownId == part.Id);

            FilterDescription = part is null
                ? ""
                : string.Format(
                    ResourceManager.GetString("VariableExpenseMonthHeader/FilterDescription"),
                    part.Name, displayed.Count, Expenses.Count);

            Display(displayed);

            OnPropertyChanged(new PropertyChangedEventArgs(nameof(FilterId)));
            OnPropertyChanged(new PropertyChangedEventArgs(nameof(IsFiltered)));
            OnPropertyChanged(new PropertyChangedEventArgs(nameof(FilterDescription)));

            if (isChanged)
                owner.OnFilterChanged(this);
        }

        /// <summary>
        /// Changes only the rows that are different, so that the list keeps its position.
        /// </summary>
        private void Display(IReadOnlyList<VariableExpenseViewModel> expenses)
        {
            HashSet<VariableExpenseViewModel> displayed = [.. expenses];

            for (int i = Count - 1; i >= 0; i--)
            {
                if (!displayed.Contains(this[i]))
                    RemoveAt(i);
            }

            // Both have the same order.
            for (int i = 0; i < expenses.Count; i++)
            {
                if (i == Count || this[i] != expenses[i])
                    Insert(i, expenses[i]);
            }
        }

        //   ---   Commands   ---

        [RelayCommand]
        private void ClearFilter() => UpdateFilter(Guid.Empty);

        [RelayCommand]
        private Task DeleteAsync() => owner.DeleteMonthAsync(this);
    }
}
