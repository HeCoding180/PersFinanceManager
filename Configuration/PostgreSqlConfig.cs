using PersFinanceManager.Database;

namespace PersFinanceManager.Configuration
{
    /// <summary>
    /// Connection settings of an external PostgreSQL database, without the password.
    /// </summary>
    public sealed record PostgreSqlConfig
    {
        public const int DEFAULT_PORT = 5432;

        public string Host { get; init; } = "";

        public int Port { get; init; } = DEFAULT_PORT;

        public string Database { get; init; } = "";

        public string Username { get; init; } = "";

        public ConnectionEncryption Encryption { get; init; } = ConnectionEncryption.Verified;
    }
}
