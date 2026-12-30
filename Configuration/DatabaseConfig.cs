using PersFinanceManager.Database;

namespace PersFinanceManager.Configuration
{
    /// <summary>
    /// Settings defining which database the user data is stored in.
    /// </summary>
    public sealed record DatabaseConfig
    {
        /// <summary>
        /// Gets the kind of database that is used.
        /// </summary>
        public DatabaseProvider Provider { get; init; } = DatabaseProvider.Local;

        /// <summary>
        /// Gets the connection used for <see cref="DatabaseProvider.PostgreSql"/>.
        /// It is kept while the local database is used, so the user can switch back.
        /// </summary>
        public PostgreSqlConfig PostgreSql { get; init; } = new();
    }
}
