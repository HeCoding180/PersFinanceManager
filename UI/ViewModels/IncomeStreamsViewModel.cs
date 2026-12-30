using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Database;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.Formatting;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the income streams page. Every change is saved immediately.
    /// </summary>
    public sealed partial class IncomeStreamsViewModel : ObservableObject
    {
        /// <summary>
        /// Number of colors new income streams choose from.
        /// </summary>
        public const int COLOR_COUNT = 8;

        private readonly IDialogService _dialogs;

        /// <summary>
        /// Increased every time the data is loaded, so the result of an outdated attempt can be ignored.
        /// </summary>
        private int _loadAttempt;

        public IncomeStreamsViewModel(IDialogService dialogs)
        {
            _dialogs = dialogs;
            UpdateTotals();
        }

        //   ---   Properties   ---

        public ObservableCollection<IncomeStreamViewModel> Streams { get; } = [];

        /// <summary>
        /// Gets whether the income streams are loaded. Nothing can be added before.
        /// </summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(AddCommand))]
        public partial bool IsLoaded { get; private set; }

        [ObservableProperty]
        public partial string MonthlyIncome { get; private set; } = "";

        [ObservableProperty]
        public partial string YearlyIncome { get; private set; } = "";

        /// <summary>
        /// Gets the sources of the total income in display order. Only contains income streams with a positive income.
        /// </summary>
        [ObservableProperty]
        public partial IReadOnlyList<IncomeBreakdownItem> Breakdown { get; private set; } = [];

        [ObservableProperty]
        public partial bool IsBreakdownVisible { get; private set; }

        /// <summary>
        /// Gets or sets the income stream at the top of the visible area, or <see langword="null"/>
        /// while the page is scrolled to the top and the overview of all income streams is displayed.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CurrentStreamId))]
        [NotifyPropertyChangedFor(nameof(IsOverviewCompact))]
        [NotifyPropertyChangedFor(nameof(IsOverviewExpanded))]
        public partial IncomeStreamViewModel? CurrentStream { get; set; }

        /// <summary>
        /// Gets the id of <see cref="CurrentStream"/> or <see cref="Guid.Empty"/> if there is none.
        /// </summary>
        public Guid CurrentStreamId => CurrentStream?.Id ?? Guid.Empty;

        public bool IsOverviewCompact => CurrentStream is not null;

        public bool IsOverviewExpanded => CurrentStream is null;

        [ObservableProperty]
        public partial bool IsErrorOpen { get; set; }

        [ObservableProperty]
        public partial string ErrorMessage { get; private set; } = "";

        //   ---   Public Methods   ---

        /// <summary>
        /// Loads the data and reloads it whenever another database is selected. Has to be called when the page is opened.
        /// </summary>
        public Task ActivateAsync()
        {
            DatabaseManager.StateChanged += DatabaseManager_StateChanged;
            return LoadAsync();
        }

        /// <summary>
        /// Has to be called when the page is closed.
        /// </summary>
        public void Deactivate()
        {
            DatabaseManager.StateChanged -= DatabaseManager_StateChanged;
            _loadAttempt++;
        }

        public bool CanMove(IncomeStreamViewModel stream, int offset)
        {
            int index = Streams.IndexOf(stream);
            return index >= 0 && index + offset >= 0 && index + offset < Streams.Count;
        }

        /// <summary>
        /// Swaps an income stream with one of its neighbors.
        /// </summary>
        /// <param name="stream">The income stream to move.</param>
        /// <param name="offset">-1 to move it up, 1 to move it down.</param>
        public async Task MoveAsync(IncomeStreamViewModel stream, int offset)
        {
            if (!CanMove(stream, offset))
                return;

            int index = Streams.IndexOf(stream);
            IncomeStreamViewModel neighbor = Streams[index + offset];

            (stream.SortOrder, neighbor.SortOrder) = (neighbor.SortOrder, stream.SortOrder);
            Streams.Move(index, index + offset);

            Refresh();
            await RunDatabaseOperationAsync(() => IncomeStreamStore.SaveAsync(stream.ToModel(), neighbor.ToModel()));
        }

        public async Task DeleteAsync(IncomeStreamViewModel stream)
        {
            stream.Changed -= Stream_Changed;
            Streams.Remove(stream);

            Refresh();
            await RunDatabaseOperationAsync(() => IncomeStreamStore.DeleteAsync(stream.Id));
        }

        //   ---   Commands   ---

        [RelayCommand(CanExecute = nameof(IsLoaded))]
        private async Task AddAsync()
        {
            IncomeStream defaults = new()
            {
                ColorIndex = GetNextColorIndex(),
                SortOrder = Streams.Count == 0 ? 0 : Streams[^1].SortOrder + 1
            };

            IncomeStreamViewModel stream = new(defaults, this, _dialogs);

            // The database could have been changed while the dialog was open.
            if (!await _dialogs.EditNewIncomeStreamAsync(stream) || !IsLoaded)
                return;

            AddStream(stream);
            Refresh();
            await RunDatabaseOperationAsync(() => IncomeStreamStore.SaveAsync(stream.ToModel()));
        }

        //   ---   Private Methods   ---

        private async void DatabaseManager_StateChanged(object? sender, EventArgs e) => await LoadAsync();

        private async Task LoadAsync()
        {
            int attempt = ++_loadAttempt;

            IsLoaded = false;

            foreach (IncomeStreamViewModel stream in Streams)
                stream.Changed -= Stream_Changed;

            Streams.Clear();
            Refresh();

            // The main window shows a message if the database is not available.
            if (!DatabaseManager.IsReady)
                return;

            await RunDatabaseOperationAsync(async () =>
            {
                List<IncomeStream> streams = await IncomeStreamStore.LoadAsync();

                if (attempt != _loadAttempt)
                    return;

                foreach (IncomeStream stream in streams)
                    AddStream(new IncomeStreamViewModel(stream, this, _dialogs));

                IsLoaded = true;
                Refresh();
            });
        }

        private void AddStream(IncomeStreamViewModel stream)
        {
            stream.Changed += Stream_Changed;
            Streams.Add(stream);
        }

        private async void Stream_Changed(object? sender, EventArgs e)
        {
            UpdateTotals();

            if (sender is IncomeStreamViewModel stream)
                await RunDatabaseOperationAsync(() => IncomeStreamStore.SaveAsync(stream.ToModel()));
        }

        private async Task RunDatabaseOperationAsync(Func<Task> operation)
        {
            try
            {
                await operation();
            }
            catch (Exception ex)
            {
                ErrorMessage = ex.Message;
                IsErrorOpen = true;
            }
        }

        private void Refresh()
        {
            if (CurrentStream is not null && !Streams.Contains(CurrentStream))
                CurrentStream = null;

            UpdateTotals();

            foreach (IncomeStreamViewModel stream in Streams)
                stream.NotifyPositionChanged();
        }

        private void UpdateTotals()
        {
            List<IncomeStream> streams = [.. Streams.Select(stream => stream.ToModel())];
            decimal yearlyIncome = streams.Sum(stream => stream.GetYearlyNet());

            YearlyIncome = AmountFormatter.Format(yearlyIncome);
            MonthlyIncome = AmountFormatter.Format(yearlyIncome / TimeUnitExtensions.MONTHS_PER_YEAR);

            // A negative income can't be displayed as a part of the total.
            List<IncomeStream> sources = [.. streams.Where(stream => stream.GetYearlyNet() > 0m)];
            decimal sourcesTotal = sources.Sum(stream => stream.GetYearlyNet());

            Breakdown = sources
                .Select(stream => new IncomeBreakdownItem(
                    stream.Id,
                    stream.Name,
                    stream.ColorIndex,
                    (double)(stream.GetYearlyNet() / sourcesTotal),
                    stream.GetYearlyNet() / TimeUnitExtensions.MONTHS_PER_YEAR,
                    stream.GetYearlyNet()))
                .ToList();

            IsBreakdownVisible = Streams.Count > 1 && Breakdown.Count > 0;
        }

        /// <summary>
        /// Gets the color that is used the least, so the colors only repeat once all of them are used.
        /// </summary>
        private int GetNextColorIndex()
            => Enumerable.Range(0, COLOR_COUNT)
                .MinBy(color => Streams.Count(stream => stream.ColorIndex == color));
    }
}
