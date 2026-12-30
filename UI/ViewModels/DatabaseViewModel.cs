using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Database;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// Base class for the view model of a page that displays data from the database.
    /// </summary>
    public abstract partial class DatabaseViewModel : ObservableObject
    {
        //   ---   Properties   ---

        /// <summary>
        /// Gets whether the data is loaded. Nothing can be added before.
        /// </summary>
        [ObservableProperty]
        public partial bool IsLoaded { get; private set; }

        [ObservableProperty]
        public partial bool IsErrorOpen { get; set; }

        [ObservableProperty]
        public partial string ErrorMessage { get; private set; } = "";

        /// <summary>
        /// Gets a number that is increased every time the data is loaded. If it changed during an asynchronous operation,
        /// the result belongs to outdated data.
        /// </summary>
        protected int LoadAttempt { get; private set; }

        //   ---   Public Methods   ---

        /// <summary>
        /// Loads the data and reloads it whenever another database is selected. Has to be called when the page is opened.
        /// </summary>
        public Task ActivateAsync()
        {
            DatabaseManager.StateChanged += DatabaseManager_StateChanged;
            return ReloadAsync();
        }

        /// <summary>
        /// Has to be called when the page is closed.
        /// </summary>
        public void Deactivate()
        {
            DatabaseManager.StateChanged -= DatabaseManager_StateChanged;
            LoadAttempt++;
        }

        //   ---   Protected Methods   ---

        /// <summary>
        /// Removes the displayed data.
        /// </summary>
        protected abstract void Clear();

        /// <summary>
        /// Loads the data without displaying it.
        /// </summary>
        /// <returns>Displays the data. This is not called if the data is outdated already.</returns>
        protected abstract Task<Action> LoadAsync();

        /// <summary>
        /// Loads the data again and displays it.
        /// </summary>
        protected async Task ReloadAsync()
        {
            int attempt = ++LoadAttempt;

            IsLoaded = false;
            Clear();

            // The main window shows a message if the database is not available.
            if (!DatabaseManager.IsReady)
                return;

            await RunDatabaseOperationAsync(async () =>
            {
                Action display = await LoadAsync();

                if (attempt != LoadAttempt)
                    return;

                IsLoaded = true;
                display();
            });
        }

        /// <summary>
        /// Runs a database operation and displays a message if it fails.
        /// </summary>
        protected async Task RunDatabaseOperationAsync(Func<Task> operation)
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

        //   ---   Private Methods   ---

        private async void DatabaseManager_StateChanged(object? sender, EventArgs e) => await ReloadAsync();
    }
}
