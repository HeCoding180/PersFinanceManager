using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Used by the <c>dotnet ef</c> tools to create migrations. Not used by the application itself.
    /// </summary>
    internal sealed class SqliteDbContextFactory : IDesignTimeDbContextFactory<SqliteDbContext>
    {
        public SqliteDbContext CreateDbContext(string[] args)
            => new(new DbContextOptionsBuilder<SqliteDbContext>().UseSqlite().Options);
    }
}
