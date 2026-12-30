using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Used by the <c>dotnet ef</c> tools to create migrations. Not used by the application itself.
    /// </summary>
    internal sealed class PostgreSqlDbContextFactory : IDesignTimeDbContextFactory<PostgreSqlDbContext>
    {
        public PostgreSqlDbContext CreateDbContext(string[] args)
            => new(new DbContextOptionsBuilder<PostgreSqlDbContext>().UseNpgsql().Options);
    }
}
