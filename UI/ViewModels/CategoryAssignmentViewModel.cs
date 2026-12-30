using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for selecting the category of an expense or of all expenses of its beneficiary.
    /// </summary>
    public sealed partial class CategoryAssignmentViewModel : ObservableObject
    {
        private readonly ExpenseCategoryOptions _categories;
        private readonly Func<ExpenseCategoryOptions, Task<ExpenseCategory?>> _createCategory;

        /// <param name="expense">The expense.</param>
        /// <param name="categoryId">The current category of the expense.</param>
        /// <param name="beneficiary">Name of the beneficiary, or <see langword="null"/> if it is not known.</param>
        /// <param name="categories">The categories to choose from.</param>
        /// <param name="createCategory">Lets the user add a category.</param>
        public CategoryAssignmentViewModel(
            VariableExpense expense,
            Guid? categoryId,
            string? beneficiary,
            ExpenseCategoryOptions categories,
            Func<ExpenseCategoryOptions, Task<ExpenseCategory?>> createCategory)
        {
            _categories = categories;
            _createCategory = createCategory;

            HasBeneficiary = beneficiary is not null;
            BeneficiaryText = string.Format(ResourceManager.GetString("CategoryAssignmentDialog/BeneficiaryScope"), beneficiary);
            CategoryIndex = categories.GetIndex(categoryId);
            IsForBeneficiary = HasBeneficiary && !expense.HasOwnCategory;
        }

        //   ---   Properties   ---

        /// <summary>
        /// Gets the categories to choose from. The first one stands for no category.
        /// </summary>
        public ObservableCollection<ExpenseCategoryOption> Categories => _categories.Items;

        /// <summary>
        /// Gets or sets the selected entry of <see cref="Categories"/>.
        /// </summary>
        [ObservableProperty]
        public partial int CategoryIndex { get; set; }

        public Guid? CategoryId => _categories.GetId(CategoryIndex);

        public bool HasBeneficiary { get; }

        public bool IsBeneficiaryMissing => !HasBeneficiary;

        /// <summary>
        /// Gets the text of the option that applies the category to the beneficiary.
        /// </summary>
        public string BeneficiaryText { get; }

        /// <summary>
        /// Gets or sets whether the category is applied to all expenses of the beneficiary.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsForExpense))]
        public partial bool IsForBeneficiary { get; set; }

        /// <summary>
        /// Gets whether the category is only applied to the expense.
        /// </summary>
        public bool IsForExpense => !IsForBeneficiary;

        //   ---   Commands   ---

        [RelayCommand]
        private async Task AddCategoryAsync()
        {
            if (await _createCategory(_categories) is ExpenseCategory category)
                CategoryIndex = _categories.GetIndex(category.Id);
        }
    }
}
