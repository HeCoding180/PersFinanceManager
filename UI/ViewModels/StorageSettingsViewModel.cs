using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Configuration;
using PersFinanceManager.Database;
using PersFinanceManager.Resources;
using PersFinanceManager.Storage;
using System.Diagnostics;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the storage settings page.
    /// </summary>
    public sealed partial class StorageSettingsViewModel : ObservableObject
    {
        public StorageSettingsViewModel()
        {
            DatabaseConfig config = ConfigManager.Config.Database;
            ProviderIndex = (int)config.Provider;
            Host = config.PostgreSql.Host;
            Port = config.PostgreSql.Port;
            DatabaseName = config.PostgreSql.Database;
            Username = config.PostgreSql.Username;
            EncryptionIndex = (int)config.PostgreSql.Encryption;
        }

        //   ---   Properties   ---

        /// <summary>
        /// Gets or sets the selected <see cref="DatabaseProvider"/>.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsExternalSelected))]
        public partial int ProviderIndex { get; set; }

        public bool IsExternalSelected => ProviderIndex == (int)DatabaseProvider.PostgreSql;

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
        public partial string Host { get; set; }

        /// <summary>
        /// Gets or sets the port. This is <see cref="double.NaN"/> while the number box is empty.
        /// </summary>
        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
        public partial double Port { get; set; }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
        public partial string DatabaseName { get; set; }

        [ObservableProperty]
        [NotifyCanExecuteChangedFor(nameof(ApplyCommand))]
        public partial string Username { get; set; }

        /// <summary>
        /// Gets or sets the entered password. A saved password is never shown, so this is empty at first.
        /// </summary>
        [ObservableProperty]
        public partial string Password { get; set; } = "";

        /// <summary>
        /// Gets or sets the selected <see cref="ConnectionEncryption"/>.
        /// </summary>
        [ObservableProperty]
        public partial int EncryptionIndex { get; set; }

        [ObservableProperty]
        public partial bool IsSuccessOpen { get; set; }

        [ObservableProperty]
        public partial bool IsErrorOpen { get; set; }

        [ObservableProperty]
        public partial string ErrorMessage { get; private set; } = "";

        //   ---   Commands   ---

        /// <summary>
        /// Connects to the selected database and saves the settings if that succeeds.
        /// </summary>
        [RelayCommand(CanExecute = nameof(CanApply))]
        private async Task ApplyAsync()
        {
            IsSuccessOpen = false;
            IsErrorOpen = false;

            try
            {
                DatabaseConfig config = ConfigManager.Config.Database;

                if (IsExternalSelected)
                {
                    config = new DatabaseConfig
                    {
                        Provider = DatabaseProvider.PostgreSql,
                        PostgreSql = new PostgreSqlConfig
                        {
                            Host = Host.Trim(),
                            Port = (int)Port,
                            Database = DatabaseName.Trim(),
                            Username = Username.Trim(),
                            Encryption = (ConnectionEncryption)EncryptionIndex
                        }
                    };
                    await DatabaseManager.SwitchAsync(config, Password.Length > 0 ? Password : null);
                    Password = "";
                }
                else
                {
                    await DatabaseManager.SwitchAsync(config with { Provider = DatabaseProvider.Local });
                }

                if (ConfigManager.HasUnsavedChanges)
                    ShowError(ResourceManager.GetString("StorageSettingsPage/SaveFailed"));
                else
                    IsSuccessOpen = true;
            }
            catch (Exception ex)
            {
                ShowError(ex.Message);
            }
        }

        /// <summary>
        /// Opens the app data folder in the default application for folders.
        /// </summary>
        [RelayCommand]
        private void OpenDataFolder()
            => Process.Start(new ProcessStartInfo(AppPaths.DataFolder) { UseShellExecute = true })?.Dispose();

        private bool CanApply()
            => !IsExternalSelected
                || (!string.IsNullOrWhiteSpace(Host)
                    && Port is >= 1 and <= 65535
                    && !string.IsNullOrWhiteSpace(DatabaseName)
                    && !string.IsNullOrWhiteSpace(Username));

        //   ---   Private Methods   ---

        partial void OnProviderIndexChanged(int value) => ApplyCommand.NotifyCanExecuteChanged();

        private void ShowError(string message)
        {
            ErrorMessage = message;
            IsErrorOpen = true;
        }
    }
}
