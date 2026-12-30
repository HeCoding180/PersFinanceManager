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
        /// Gets or sets the currency amounts are displayed in. Amounts are not converted when it changes.
        /// </summary>
        [ObservableProperty]
        public partial Currency Currency { get; set; } = Currency.CHF;

        /// <summary>
        /// Gets or sets how many of the largest static expenses have their own color. The others are combined.
        /// </summary>
        [ObservableProperty]
        public partial int ColoredExpenseCount { get; set; } = 5;

        /// <summary>
        /// Gets or sets where the user data is stored.
        /// </summary>
        [ObservableProperty]
        public partial DatabaseConfig Database { get; set; } = new();

        /// <summary>
        /// Gets or sets the format of the last imported CSV file, or <see langword="null"/> if there is none.
        /// </summary>
        [ObservableProperty]
        public partial CsvImportConfig? CsvImport { get; set; }
    }
}
