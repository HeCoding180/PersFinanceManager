using Microsoft.EntityFrameworkCore;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Base class for the database access. Add a <see cref="DbSet{TEntity}"/> here for every table.
    /// </summary>
    /// <remarks>
    /// Each database needs its own migrations. After changing the model, run both of these commands:
    /// <code>
    /// dotnet ef migrations add [Name] --context SqliteDbContext --output-dir Database/Migrations/Sqlite
    /// dotnet ef migrations add [Name] --context PostgreSqlDbContext --output-dir Database/Migrations/PostgreSql
    /// </code>
    /// </remarks>
    public abstract class AppDbContext(DbContextOptions options) : DbContext(options)
    {
    }
}
