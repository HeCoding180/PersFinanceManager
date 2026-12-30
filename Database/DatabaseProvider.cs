namespace PersFinanceManager.Database
{
    /// <summary>
    /// The kinds of databases the user data can be stored in.
    /// </summary>
    public enum DatabaseProvider
    {
        /// <summary>SQLite file in the local application data.</summary>
        Local,

        /// <summary>External PostgreSQL server.</summary>
        PostgreSql
    }
}
