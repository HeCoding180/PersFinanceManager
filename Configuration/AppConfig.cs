using CommunityToolkit.Mvvm.ComponentModel;

namespace PersFinanceManager.Configuration
{
    /// <summary>
    /// Contains all application settings. Changing a property saves the settings (see <see cref="ConfigManager"/>).
    /// </summary>
    /// <remarks>
    /// Group related settings in an immutable record, as only changes to the properties of this class are detected.
    /// Never add passwords here, the settings file is plain text. Use the <see cref="Security.CredentialStore"/> instead.
    /// </remarks>
    public sealed partial class AppConfig : ObservableObject
    {
        /// <summary>
        /// Gets or sets where the user data is stored.
        /// </summary>
        [ObservableProperty]
        public partial DatabaseConfig Database { get; set; } = new();
    }
}
