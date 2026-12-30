using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Database;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the main window.
    /// </summary>
    public sealed partial class MainViewModel : ObservableObject
    {
        public MainViewModel()
        {
            DatabaseManager.StateChanged += (_, _) => UpdateDatabaseError();
            UpdateDatabaseError();
        }

        /// <summary>
        /// Gets or sets whether the message about an unavailable database is shown.
        /// </summary>
        [ObservableProperty]
        public partial bool IsDatabaseErrorOpen { get; set; }

        /// <summary>
        /// Gets the reason why the database is unavailable.
        /// </summary>
        [ObservableProperty]
        public partial string DatabaseErrorMessage { get; private set; } = "";

        private void UpdateDatabaseError()
        {
            DatabaseErrorMessage = DatabaseManager.LastError?.Message ?? "";
            IsDatabaseErrorOpen = DatabaseManager.LastError is not null;
        }
    }
}
