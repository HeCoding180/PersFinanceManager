using PersFinanceManager.Storage;
using System.Diagnostics;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace PersFinanceManager.Configuration
{
    /// <summary>
    /// Loads the application settings and saves them whenever they change.
    /// </summary>
    internal static class ConfigManager
    {
        //   ---   Private Fields   ---

        private static readonly JsonSerializerOptions _jsonOptions = new()
        {
            WriteIndented = true,
            RespectNullableAnnotations = true,
            Converters = { new JsonStringEnumConverter(namingPolicy: null, allowIntegerValues: false) }
        };

        //   ---   Public Properties   ---

        /// <summary>
        /// Gets the current settings. Contains the default settings until <see cref="Load"/> is called.
        /// </summary>
        public static AppConfig Config { get; private set; } = new();

        /// <summary>
        /// Gets whether there are changes that could not be written to the settings file yet.
        /// </summary>
        public static bool HasUnsavedChanges { get; private set; }

        //   ---   Public Methods   ---

        /// <summary>
        /// Loads the settings file. Has to be called once on startup, before the settings are used.
        /// </summary>
        public static void Load()
        {
            Config = ReadConfigFile() ?? new AppConfig();
            Config.PropertyChanged += (_, _) =>
            {
                HasUnsavedChanges = true;
                Save();
            };
        }

        /// <summary>
        /// Writes unsaved changes to the settings file.
        /// If this fails, the changes are kept and written the next time this method is called.
        /// </summary>
        public static void Save()
        {
            if (!HasUnsavedChanges)
                return;

            try
            {
                // Replace the file in one step, so a crash while writing can't destroy the existing settings.
                string tempFile = AppPaths.ConfigFile + ".tmp";
                File.WriteAllText(tempFile, JsonSerializer.Serialize(Config, _jsonOptions));
                File.Move(tempFile, AppPaths.ConfigFile, overwrite: true);
                HasUnsavedChanges = false;
            }
            catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
            {
                Debug.WriteLine($"Saving the settings failed: {ex}");
            }
        }

        //   ---   Private Methods   ---

        private static AppConfig? ReadConfigFile()
        {
            if (!File.Exists(AppPaths.ConfigFile))
                return null;

            try
            {
                return JsonSerializer.Deserialize<AppConfig>(File.ReadAllText(AppPaths.ConfigFile), _jsonOptions);
            }
            catch (JsonException ex)
            {
                // Keep the unreadable file for troubleshooting and start with the default settings.
                Debug.WriteLine($"The settings file is invalid: {ex}");
                File.Move(AppPaths.ConfigFile, AppPaths.ConfigFile + ".invalid", overwrite: true);
                return null;
            }
        }
    }
}
