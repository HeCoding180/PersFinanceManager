using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of an expense category in the settings.
    /// </summary>
    public sealed partial class ExpenseCategoryViewModel(ExpenseCategory category, ExpenseSettingsViewModel owner)
        : ObservableObject
    {
        //   ---   Properties   ---

        public Guid Id { get; } = category.Id;

        [ObservableProperty]
        public partial string Name { get; private set; } = category.Name;

        [ObservableProperty]
        public partial int ColorIndex { get; private set; } = category.ColorIndex;

        [ObservableProperty]
        public partial ItemIcon Icon { get; private set; } = category.Icon;

        /// <summary>
        /// Gets the beneficiaries whose expenses belong to this category.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasNoFilters))]
        public partial IReadOnlyList<CategoryFilterViewModel> Filters { get; set; } = [];

        /// <summary>
        /// Gets or sets whether the filters are shown. Kept here because moving a category recreates its control.
        /// </summary>
        [ObservableProperty]
        public partial bool IsExpanded { get; set; }

        public bool HasNoFilters => Filters.Count == 0;

        /// <summary>
        /// Gets or sets the position in the list. Set by the list, which also saves it.
        /// </summary>
        public int SortOrder { get; set; } = category.SortOrder;

        //   ---   Public Methods   ---

        public ExpenseCategory ToModel()
            => new()
            {
                Id = Id,
                Name = Name,
                ColorIndex = ColorIndex,
                Icon = Icon,
                SortOrder = SortOrder
            };

        /// <summary>
        /// Applies the name, color and icon of an edited category.
        /// </summary>
        public void Update(ExpenseCategory edited)
        {
            Name = edited.Name;
            ColorIndex = edited.ColorIndex;
            Icon = edited.Icon;
        }

        /// <summary>
        /// Updates which directions the category can be moved to.
        /// </summary>
        public void NotifyPositionChanged()
        {
            MoveUpCommand.NotifyCanExecuteChanged();
            MoveDownCommand.NotifyCanExecuteChanged();
        }

        //   ---   Commands   ---

        [RelayCommand]
        private Task EditAsync() => owner.EditAsync(this);

        [RelayCommand(CanExecute = nameof(CanMoveUp))]
        private Task MoveUpAsync() => owner.MoveAsync(this, -1);

        private bool CanMoveUp() => owner.CanMove(this, -1);

        [RelayCommand(CanExecute = nameof(CanMoveDown))]
        private Task MoveDownAsync() => owner.MoveAsync(this, 1);

        private bool CanMoveDown() => owner.CanMove(this, 1);

        [RelayCommand]
        private Task DeleteAsync() => owner.DeleteAsync(this);
    }
}
