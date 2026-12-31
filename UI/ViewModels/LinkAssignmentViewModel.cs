using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for linking the payments of a beneficiary or with a similar description to a static expense.
    /// </summary>
    public sealed partial class LinkAssignmentViewModel : ObservableObject
    {
        private readonly IReadOnlyList<StaticExpense> _expenses;

        /// <param name="expenses">The static expenses to choose from.</param>
        /// <param name="selectedId">Id of the initially selected static expense, or <see langword="null"/> for none.</param>
        /// <param name="beneficiary">Name of the beneficiary, or <see langword="null"/> if it is not known.</param>
        /// <param name="filter">Defines which descriptions are linked if the beneficiary is not used.</param>
        public LinkAssignmentViewModel(
            IReadOnlyList<StaticExpense> expenses, Guid? selectedId, string? beneficiary, DescriptionFilterViewModel filter)
        {
            _expenses = expenses;

            Expenses = expenses
                .Select(expense => $"{expense.Name} ({AmountFormatter.Format(-expense.Amount)})")
                .ToList();
            ExpenseIndex = expenses.ToList().FindIndex(expense => expense.Id == selectedId);
            HasBeneficiary = beneficiary is not null;
            BeneficiaryText = string.Format(ResourceManager.GetString("LinkAssignmentDialog/BeneficiaryScope"), beneficiary);
            IsForBeneficiary = HasBeneficiary;
            Filter = filter;
            Filter.PropertyChanged += (_, _) => OnPropertyChanged(nameof(CanSave));
        }

        /// <summary>
        /// Gets the static expenses to choose from.
        /// </summary>
        public IReadOnlyList<string> Expenses { get; }

        public bool HasNoExpenses => Expenses.Count == 0;

        /// <summary>
        /// Gets or sets the selected entry of <see cref="Expenses"/>. This is -1 if nothing is selected.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        public partial int ExpenseIndex { get; set; }

        public Guid? StaticExpenseId => _expenses.ElementAtOrDefault(ExpenseIndex)?.Id;

        public bool HasBeneficiary { get; }

        /// <summary>
        /// Gets the text of the option that links all payments of the beneficiary.
        /// </summary>
        public string BeneficiaryText { get; }

        /// <summary>
        /// Gets or sets whether all payments of the beneficiary are linked, regardless of their description.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsForDescription))]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        public partial bool IsForBeneficiary { get; set; }

        public bool IsForDescription => !IsForBeneficiary;

        public DescriptionFilterViewModel Filter { get; }

        public bool CanSave => StaticExpenseId is not null && (IsForBeneficiary || Filter.IsValid);
    }
}
