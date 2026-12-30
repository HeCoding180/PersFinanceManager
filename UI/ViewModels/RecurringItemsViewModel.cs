using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// Base class for the view model of a list of recurring incomes or expenses. Every change is saved immediately.
    /// </summary>
    public abstract partial class RecurringItemsViewModel : DatabaseViewModel
    {
        /// <summary>
        /// Ids of the items that are combined in the last part of <see cref="Breakdown"/>, starting with the largest one.
        /// </summary>
        private List<Guid> _combinedIds = [];

        protected RecurringItemsViewModel()
        {
            UpdateTotals();
        }

        //   ---   Events   ---

        /// <summary>
        /// Raised with the item that changed its position because the user changed its size.
        /// </summary>
        public event EventHandler<RecurringItemViewModel>? ItemMoved;

        //   ---   Properties   ---

        public ObservableCollection<RecurringItemViewModel> Items { get; } = [];

        /// <summary>
        /// Gets by how much all items together change the balance per month.
        /// </summary>
        [ObservableProperty]
        public partial string MonthlyBalance { get; private set; } = "";

        /// <summary>
        /// Gets by how much all items together change the balance per year.
        /// </summary>
        [ObservableProperty]
        public partial string YearlyBalance { get; private set; } = "";

        /// <summary>
        /// Gets the parts of the total in display order. Only contains items with the expected <see cref="BalanceSign"/>.
        /// </summary>
        [ObservableProperty]
        public partial IReadOnlyList<BreakdownItem> Breakdown { get; private set; } = [];

        [ObservableProperty]
        public partial bool IsBreakdownVisible { get; private set; }

        /// <summary>
        /// Gets whether the items are ordered by size, starting with the largest one.
        /// </summary>
        private bool IsSortedBySize => ColorLimit is not null;

        /// <summary>
        /// Gets or sets the item that had the keyboard focus last.
        /// </summary>
        public RecurringItemViewModel? FocusedItem { get; set; }

        /// <summary>
        /// Gets or sets the item at the top of the visible area, or <see langword="null"/>
        /// while the page is scrolled to the top and the overview of all items is displayed.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CurrentPartId))]
        [NotifyPropertyChangedFor(nameof(IsOverviewCompact))]
        [NotifyPropertyChangedFor(nameof(IsOverviewExpanded))]
        public partial RecurringItemViewModel? CurrentItem { get; set; }

        /// <summary>
        /// Gets the id of the part of <see cref="Breakdown"/> that contains <see cref="CurrentItem"/>,
        /// or <see cref="Guid.Empty"/> if there is no current item.
        /// </summary>
        public Guid CurrentPartId
            => CurrentItem is null ? Guid.Empty
                : _combinedIds.Contains(CurrentItem.Id) ? _combinedIds[0]
                : CurrentItem.Id;

        public bool IsOverviewCompact => CurrentItem is not null;

        public bool IsOverviewExpanded => CurrentItem is null;

        /// <summary>
        /// Gets the sign of the balance the items are expected to have: 1 for incomes, -1 for expenses.
        /// </summary>
        protected abstract int BalanceSign { get; }

        /// <summary>
        /// Gets how many of the largest items have their own color, or <see langword="null"/> if all of them do.
        /// If there is a limit, the items are ordered by size and the remaining ones are combined in the breakdown.
        /// </summary>
        protected virtual int? ColorLimit => null;

        //   ---   Public Methods   ---

        public bool CanMove(RecurringItemViewModel item, int offset)
        {
            int index = Items.IndexOf(item);
            return index >= 0 && index + offset >= 0 && index + offset < Items.Count;
        }

        /// <summary>
        /// Swaps an item with one of its neighbors.
        /// </summary>
        /// <param name="item">The item to move.</param>
        /// <param name="offset">-1 to move it up, 1 to move it down.</param>
        public async Task MoveAsync(RecurringItemViewModel item, int offset)
        {
            if (!CanMove(item, offset))
                return;

            int index = Items.IndexOf(item);
            RecurringItemViewModel neighbor = Items[index + offset];

            (item.SortOrder, neighbor.SortOrder) = (neighbor.SortOrder, item.SortOrder);
            Items.Move(index, index + offset);

            Refresh();
            await RunDatabaseOperationAsync(() => SaveItemsAsync(item, neighbor));
        }

        public async Task DeleteAsync(RecurringItemViewModel item)
        {
            item.Changed -= Item_Changed;
            Items.Remove(item);

            Refresh();
            await RunDatabaseOperationAsync(() => DeleteItemAsync(item.Id));
        }

        //   ---   Commands   ---

        [RelayCommand(CanExecute = nameof(IsLoaded))]
        private async Task AddAsync()
        {
            int loadAttempt = LoadAttempt;

            RecurringItemViewModel? item = await CreateItemAsync(
                ColorSelector.GetNextColorIndex(Items.Select(existing => existing.ColorIndex)),
                Items.Count == 0 ? 0 : Items.Max(existing => existing.SortOrder) + 1);

            // The database could have been changed while the dialog was open.
            if (item is null || loadAttempt != LoadAttempt)
                return;

            AddItem(item);
            SortItems();
            Refresh();
            await RunDatabaseOperationAsync(() => SaveItemsAsync(item));
        }

        //   ---   Protected Methods   ---

        /// <summary>
        /// Loads all items in display order.
        /// </summary>
        protected abstract Task<IReadOnlyList<RecurringItemViewModel>> LoadItemsAsync();

        /// <summary>
        /// Adds or updates items in the database.
        /// </summary>
        protected abstract Task SaveItemsAsync(params RecurringItemViewModel[] items);

        /// <summary>
        /// Deletes an item from the database.
        /// </summary>
        protected abstract Task DeleteItemAsync(Guid id);

        /// <summary>
        /// Lets the user configure a new item.
        /// </summary>
        /// <returns>The new item, or <see langword="null"/> if the user canceled.</returns>
        protected abstract Task<RecurringItemViewModel?> CreateItemAsync(int colorIndex, int sortOrder);

        /// <summary>
        /// Called after the totals were updated, for example because an item was added, changed or deleted.
        /// </summary>
        /// <remarks>
        /// Also called by the constructor of this class.
        /// </remarks>
        protected virtual void OnTotalsUpdated()
        {
        }

        protected override void Clear()
        {
            foreach (RecurringItemViewModel item in Items)
                item.Changed -= Item_Changed;

            Items.Clear();
            Refresh();
        }

        protected override async Task<Action> LoadAsync()
        {
            IReadOnlyList<RecurringItemViewModel> items = await LoadItemsAsync();

            return () =>
            {
                foreach (RecurringItemViewModel item in items)
                    AddItem(item);

                SortItems();
                Refresh();
            };
        }

        //   ---   Private Methods   ---

        private void AddItem(RecurringItemViewModel item)
        {
            item.Changed += Item_Changed;
            Items.Add(item);
        }

        /// <remarks>
        /// Only moves the other items around <see cref="FocusedItem"/>, as a moved item loses the keyboard focus.
        /// </remarks>
        private void SortItems()
        {
            if (!IsSortedBySize)
                return;

            List<RecurringItemViewModel> sorted =
                [.. Items.OrderByDescending(item => Math.Abs(item.ToModel().GetYearlyBalance()))];

            for (int i = 0; i < sorted.Count; i++)
            {
                int index = Items.IndexOf(sorted[i]);

                if (index != i && sorted[i] != FocusedItem)
                {
                    Items.Move(index, i);
                    continue;
                }

                for (; index > i; index--)
                    Items.Move(index - 1, index);
            }
        }

        private async void Item_Changed(object? sender, EventArgs e)
        {
            UpdateTotals();

            if (sender is not RecurringItemViewModel item)
                return;

            Task save = RunDatabaseOperationAsync(() => SaveItemsAsync(item));

            // Let the control that changed the value finish first, as it could be removed and added again.
            await Task.Yield();
            int previousIndex = Items.IndexOf(item);
            SortItems();

            if (Items.IndexOf(item) != previousIndex)
            {
                Refresh();
                ItemMoved?.Invoke(this, item);
            }

            await save;
        }

        private void Refresh()
        {
            if (CurrentItem is not null && !Items.Contains(CurrentItem))
                CurrentItem = null;

            UpdateTotals();
            AddCommand.NotifyCanExecuteChanged();

            foreach (RecurringItemViewModel item in Items)
                item.NotifyPositionChanged();
        }

        private void UpdateTotals()
        {
            List<RecurringItem> items = [.. Items.Select(item => item.ToModel())];
            decimal yearlyBalance = items.Sum(item => item.GetYearlyBalance());

            YearlyBalance = AmountFormatter.Format(yearlyBalance);
            MonthlyBalance = AmountFormatter.Format(yearlyBalance / TimeUnitExtensions.MONTHS_PER_YEAR);

            // An income with more deductions than income can't be displayed as a part of the total.
            List<RecurringItem> parts = [.. items.Where(item => Math.Sign(item.GetYearlyBalance()) == BalanceSign)];

            if (ColorLimit is int limit)
            {
                parts = [.. parts.OrderByDescending(item => Math.Abs(item.GetYearlyBalance()))];
                UpdateColors([.. parts.Take(limit).Select(item => item.Id)]);
                _combinedIds = [.. parts.Skip(limit).Select(item => item.Id)];
            }

            Breakdown = CreateBreakdown(parts);
            OnPropertyChanged(nameof(CurrentPartId));

            IsBreakdownVisible = Items.Count > 1 && Breakdown.Count > 0;
            OnTotalsUpdated();
        }

        /// <summary>
        /// Assigns the colors in their defined order, as neighboring ones are easy to distinguish.
        /// </summary>
        /// <param name="coloredIds">Ids of the items that have their own color, starting with the largest one.</param>
        private void UpdateColors(List<Guid> coloredIds)
        {
            foreach (RecurringItemViewModel item in Items)
                item.ColorIndex = coloredIds.IndexOf(item.Id) is int index and >= 0 ? index : BreakdownItem.NO_COLOR_INDEX;
        }

        private List<BreakdownItem> CreateBreakdown(List<RecurringItem> parts)
        {
            decimal total = parts.Sum(item => item.GetYearlyBalance());
            Dictionary<Guid, int> colors = Items.ToDictionary(item => item.Id, item => item.ColorIndex);

            List<BreakdownItem> breakdown = parts
                .Where(item => !_combinedIds.Contains(item.Id))
                .Select(item => CreatePart(item.Id, item.Name, colors[item.Id], item.GetYearlyBalance()))
                .ToList();

            // Uses the id of the largest combined item, so clicking this part jumps to the first one of them.
            if (_combinedIds.Count > 0)
            {
                breakdown.Add(CreatePart(
                    _combinedIds[0],
                    ResourceManager.GetGenericString("Other"),
                    BreakdownItem.NO_COLOR_INDEX,
                    parts.Where(item => _combinedIds.Contains(item.Id)).Sum(item => item.GetYearlyBalance())));
            }

            return breakdown;

            BreakdownItem CreatePart(Guid id, string name, int colorIndex, decimal yearlyBalance)
                => new(id, name, colorIndex, (double)(yearlyBalance / total),
                    yearlyBalance / TimeUnitExtensions.MONTHS_PER_YEAR, yearlyBalance);
        }
    }
}
