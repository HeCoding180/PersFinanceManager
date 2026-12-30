using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Dialogs;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a single static expense.
    /// </summary>
    public sealed partial class StaticExpenseViewModel : RecurringItemViewModel
    {
        private readonly StaticExpensesViewModel _owner;
        private readonly ExpenseCategoryOptions _categories;

        /// <summary>
        /// The displayed color depends on the size of the expense, so it is not saved.
        /// </summary>
        private readonly int _savedColorIndex;

        /// <param name="expense">The displayed expense.</param>
        /// <param name="categories">The categories to choose from.</param>
        /// <param name="links">The links to payments with the names of their beneficiaries.</param>
        /// <param name="owner">The list of static expenses.</param>
        /// <param name="dialogs">Asks the user for input.</param>
        public StaticExpenseViewModel(
            StaticExpense expense,
            ExpenseCategoryOptions categories,
            IEnumerable<(StaticExpenseLink Link, string? Beneficiary)> links,
            StaticExpensesViewModel owner,
            IDialogService dialogs)
            : base(expense, owner, dialogs)
        {
            _owner = owner;
            _categories = categories;
            _savedColorIndex = expense.ColorIndex;

            CategoryIndex = categories.GetIndex(expense.CategoryId);

            foreach ((StaticExpenseLink link, string? beneficiary) in links)
                Links.Add(new StaticExpenseLinkViewModel(link, beneficiary, this));

            // Noon exists on every day, unlike midnight when the daylight saving time starts.
            if (expense.DueDate is DateOnly dueDate)
                DueDate = new DateTimeOffset(dueDate.ToDateTime(new TimeOnly(12, 0)));

            CompleteInitialization();
        }

        //   ---   Properties   ---

        /// <remarks>
        /// The expenses are ordered by size.
        /// </remarks>
        public override bool IsMovable => false;

        /// <summary>
        /// Gets the categories to choose from. The first one stands for no category.
        /// </summary>
        public ObservableCollection<ExpenseCategoryOption> Categories => _categories.Items;

        /// <summary>
        /// Gets or sets the selected entry of <see cref="Categories"/>.
        /// </summary>
        [ObservableProperty]
        public partial int CategoryIndex { get; set; }

        /// <summary>
        /// Gets or sets a date on which the expense is due, or <see langword="null"/> if it is not known.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasDueDate))]
        public partial DateTimeOffset? DueDate { get; set; }

        public bool HasDueDate => DueDate is not null;

        /// <summary>
        /// Gets the first due date that is not in the past.
        /// </summary>
        public string NextDueText
            => ToModel().GetNextDueDate(DateOnly.FromDateTime(DateTime.Today)) is DateOnly date
                ? string.Format(ResourceManager.GetString("StaticExpenseEditor/NextDue"), date.ToString("d"))
                : "";

        /// <summary>
        /// Gets the links to payments that are not displayed as variable expenses.
        /// </summary>
        public ObservableCollection<StaticExpenseLinkViewModel> Links { get; } = [];

        public bool HasLinks => Links.Count > 0;

        //   ---   Public Methods   ---

        public async Task DeleteLinkAsync(StaticExpenseLinkViewModel link)
        {
            Links.Remove(link);
            OnPropertyChanged(nameof(HasLinks));
            await _owner.DeleteLinkAsync(link.Id);
        }

        public override StaticExpense ToModel()
            => new()
            {
                Id = Id,
                Name = Name.Trim(),
                Amount = ToAmount(Amount),
                PeriodCount = SelectedPeriodCount,
                PeriodUnit = SelectedPeriodUnit,
                ColorIndex = _savedColorIndex,
                SortOrder = SortOrder,
                CategoryId = _categories.GetId(CategoryIndex),
                DueDate = DueDate is DateTimeOffset dueDate ? DateOnly.FromDateTime(dueDate.DateTime) : null
            };

        //   ---   Commands   ---

        [RelayCommand]
        private async Task AddCategoryAsync()
        {
            if (await _owner.CreateCategoryAsync(_categories) is ExpenseCategory category)
                CategoryIndex = _categories.GetIndex(category.Id);
        }

        [RelayCommand]
        private void ClearDueDate() => DueDate = null;

        //   ---   Protected Methods   ---

        protected override Task<bool> ConfirmDeleteAsync() => Dialogs.ConfirmDeleteStaticExpenseAsync(Name);

        protected override void UpdateCalculatedValues()
        {
            base.UpdateCalculatedValues();
            OnPropertyChanged(nameof(NextDueText));
        }

        //   ---   Private Methods   ---

        partial void OnCategoryIndexChanged(int value) => NotifyChanged();

        partial void OnDueDateChanged(DateTimeOffset? value) => NotifyChanged();
    }
}
