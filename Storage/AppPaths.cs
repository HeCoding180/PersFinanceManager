using Windows.Storage;

namespace PersFinanceManager.Storage
{
    /// <summary>
    /// Provides the paths of all files the application is allowed to write to.
    /// </summary>
    internal static class AppPaths
    {
        /// <summary>
        /// Gets the folder for all local application data. This is the package's <c>LocalState</c> folder.
        /// </summary>
        public static string DataFolder { get; } = GetDataFolder();

        /// <summary>
        /// Gets the path of the settings file.
        /// </summary>
        public static string ConfigFile { get; } = Path.Combine(DataFolder, "config.json");

        /// <summary>
        /// Gets the path of the local database.
        /// </summary>
        public static string LocalDatabaseFile { get; } = Path.Combine(DataFolder, "finance.db");

        private static string GetDataFolder()
        {
            try
            {
                return ApplicationData.Current.LocalFolder.Path;
            }
            catch (InvalidOperationException)
            {
                // Only packaged apps have a LocalState folder. This is reached with the "Unpackaged" launch profile.
                string folder = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "PersFinanceManager");
                Directory.CreateDirectory(folder);
                return folder;
            }
        }
    }
}
