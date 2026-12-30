using Microsoft.EntityFrameworkCore;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Database access for the local SQLite database.
    /// </summary>
    public sealed class SqliteDbContext(DbContextOptions<SqliteDbContext> options) : AppDbContext(options)
    {
    }
}
