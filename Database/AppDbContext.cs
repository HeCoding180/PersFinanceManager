using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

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
        public DbSet<IncomeStream> IncomeStreams => Set<IncomeStream>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<IncomeStream>(entity =>
            {
                entity.Property(stream => stream.Id).ValueGeneratedNever();
                entity.Property(stream => stream.PeriodUnit).HasConversion<string>();
                entity.HasMany(stream => stream.Deductions)
                    .WithOne()
                    .HasForeignKey(deduction => deduction.IncomeStreamId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<IncomeDeduction>(entity =>
            {
                entity.ToTable("IncomeDeductions");
                entity.Property(deduction => deduction.Id).ValueGeneratedNever();
                entity.Property(deduction => deduction.Type).HasConversion<string>();
            });
        }
    }
}
