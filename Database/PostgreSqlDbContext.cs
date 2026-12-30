using Microsoft.EntityFrameworkCore;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Database access for an external PostgreSQL database.
    /// </summary>
    public sealed class PostgreSqlDbContext(DbContextOptions<PostgreSqlDbContext> options) : AppDbContext(options)
    {
    }
}
