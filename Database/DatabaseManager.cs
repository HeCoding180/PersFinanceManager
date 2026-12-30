using Microsoft.Data.Sqlite;
using Microsoft.EntityFrameworkCore;
using Npgsql;
using PersFinanceManager.Configuration;
using PersFinanceManager.Security;
using PersFinanceManager.Storage;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Gives access to the database selected in the settings.
    /// </summary>
    internal static class DatabaseManager
    {
        //   ---   Private Fields   ---

        /// <summary>
        /// Increased with every connection attempt, so the result of an outdated attempt can be ignored.
        /// </summary>
        private static int _attempt;

        //   ---   Events   ---

        /// <summary>
        /// Raised when <see cref="LastError"/> and <see cref="IsReady"/> were updated, also after switching to another database.
        /// </summary>
        public static event EventHandler? StateChanged;

        //   ---   Public Properties   ---

        /// <summary>
        /// Gets the reason why the selected database can't be used, or <see langword="null"/> if there is no problem.
        /// </summary>
        public static Exception? LastError { get; private set; }

        /// <summary>
        /// Gets whether the selected database can be used. This is <see langword="false"/> until it was opened on startup.
        /// </summary>
        public static bool IsReady { get; private set; }

        //   ---   Public Methods   ---

        /// <summary>
        /// Creates a context for the selected database. Create one per operation and dispose it afterwards.
        /// </summary>
        public static AppDbContext CreateContext()
        {
            DatabaseConfig config = ConfigManager.Config.Database;
            return CreateContext(config, GetSavedPassword(config));
        }

        /// <summary>
        /// Opens the selected database and creates or updates its tables. Has to be called on startup.
        /// Problems are reported using <see cref="LastError"/>.
        /// </summary>
        public static async Task InitializeAsync()
        {
            int attempt = ++_attempt;
            Exception? error = null;

            try
            {
                DatabaseConfig config = ConfigManager.Config.Database;
                await MigrateAsync(config, GetSavedPassword(config));
            }
            catch (Exception ex)
            {
                error = ex;
            }

            if (attempt == _attempt)
                SetState(error);
        }

        /// <summary>
        /// Switches to another database. The settings and the password are only saved if the connection succeeds.
        /// </summary>
        /// <param name="config">The database to switch to.</param>
        /// <param name="password">The password, or <see langword="null"/> to use the saved one.</param>
        /// <exception cref="Exception">The connection failed. The previous database is still selected.</exception>
        public static async Task SwitchAsync(DatabaseConfig config, string? password = null)
        {
            await MigrateAsync(config, password ?? GetSavedPassword(config));

            if (password is not null)
                CredentialStore.SavePassword(GetCredentialName(config.PostgreSql), password);

            _attempt++;
            ConfigManager.Config.Database = config;
            SetState(null);
        }

        //   ---   Private Methods   ---

        private static void SetState(Exception? error)
        {
            LastError = error;
            IsReady = error is null;
            StateChanged?.Invoke(null, EventArgs.Empty);
        }

        /// <remarks>
        /// Runs in the background, as SQLite has no real asynchronous methods and would block the UI.
        /// </remarks>
        private static Task MigrateAsync(DatabaseConfig config, string? password)
            => Task.Run(async () =>
            {
                await using AppDbContext context = CreateContext(config, password);
                await context.Database.MigrateAsync();
            });

        private static AppDbContext CreateContext(DatabaseConfig config, string? password)
            => config.Provider switch
            {
                DatabaseProvider.Local => new SqliteDbContext(
                    new DbContextOptionsBuilder<SqliteDbContext>().UseSqlite(GetSqliteConnectionString()).Options),
                DatabaseProvider.PostgreSql => new PostgreSqlDbContext(
                    new DbContextOptionsBuilder<PostgreSqlDbContext>()
                        .UseNpgsql(GetPostgreSqlConnectionString(config.PostgreSql, password)).Options),
                _ => throw new InvalidOperationException($"Unknown database provider: {config.Provider}")
            };

        private static string GetSqliteConnectionString()
            => new SqliteConnectionStringBuilder { DataSource = AppPaths.LocalDatabaseFile }.ConnectionString;

        private static string GetPostgreSqlConnectionString(PostgreSqlConfig config, string? password)
            => new NpgsqlConnectionStringBuilder
            {
                Host = config.Host,
                Port = config.Port,
                Database = config.Database,
                Username = config.Username,
                Password = password,
                SslMode = config.Encryption switch
                {
                    ConnectionEncryption.Verified => SslMode.VerifyFull,
                    ConnectionEncryption.Unverified => SslMode.Require,
                    ConnectionEncryption.None => SslMode.Disable,
                    _ => throw new InvalidOperationException($"Unknown encryption: {config.Encryption}")
                }
            }.ConnectionString;

        private static string? GetSavedPassword(DatabaseConfig config)
            => config.Provider == DatabaseProvider.PostgreSql
                ? CredentialStore.GetPassword(GetCredentialName(config.PostgreSql))
                : null;

        /// <remarks>
        /// Contains the server, so a saved password is never sent to a different server than the one it was entered for.
        /// </remarks>
        private static string GetCredentialName(PostgreSqlConfig config)
            => $"{config.Username}@{config.Host}:{config.Port}";
    }
}
