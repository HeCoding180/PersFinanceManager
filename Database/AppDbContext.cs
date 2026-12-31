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

        public DbSet<StaticExpense> StaticExpenses => Set<StaticExpense>();

        public DbSet<VariableExpense> VariableExpenses => Set<VariableExpense>();

        public DbSet<Beneficiary> Beneficiaries => Set<Beneficiary>();

        public DbSet<BeneficiaryRule> BeneficiaryRules => Set<BeneficiaryRule>();

        public DbSet<StaticExpenseLink> StaticExpenseLinks => Set<StaticExpenseLink>();

        public DbSet<SavingLink> SavingLinks => Set<SavingLink>();

        public DbSet<ExpenseCategory> ExpenseCategories => Set<ExpenseCategory>();

        public DbSet<Saving> Savings => Set<Saving>();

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

            modelBuilder.Entity<ExpenseCategory>(entity => entity.Property(category => category.Id).ValueGeneratedNever());

            modelBuilder.Entity<StaticExpense>(entity =>
            {
                entity.Property(expense => expense.Id).ValueGeneratedNever();
                entity.Property(expense => expense.PeriodUnit).HasConversion<string>();
                entity.HasOne<ExpenseCategory>()
                    .WithMany()
                    .HasForeignKey(expense => expense.CategoryId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Beneficiary>(entity =>
            {
                entity.Property(beneficiary => beneficiary.Id).ValueGeneratedNever();
                entity.HasIndex(beneficiary => beneficiary.Name).IsUnique();
                entity.HasOne<ExpenseCategory>()
                    .WithMany()
                    .HasForeignKey(beneficiary => beneficiary.CategoryId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<BeneficiaryRule>(entity =>
            {
                entity.Property(rule => rule.Id).ValueGeneratedNever();
                entity.Property(rule => rule.MatchType).HasConversion<string>();
                entity.HasOne<Beneficiary>()
                    .WithMany()
                    .HasForeignKey(rule => rule.BeneficiaryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<StaticExpenseLink>(entity =>
            {
                entity.Property(link => link.Id).ValueGeneratedNever();
                entity.Property(link => link.MatchType).HasConversion<string>();
                entity.HasOne<StaticExpense>()
                    .WithMany()
                    .HasForeignKey(link => link.StaticExpenseId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<Beneficiary>()
                    .WithMany()
                    .HasForeignKey(link => link.BeneficiaryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<SavingLink>(entity =>
            {
                entity.Property(link => link.Id).ValueGeneratedNever();
                entity.Property(link => link.MatchType).HasConversion<string>();
                entity.HasOne<Saving>()
                    .WithMany()
                    .HasForeignKey(link => link.SavingId)
                    .OnDelete(DeleteBehavior.Cascade);
                entity.HasOne<Beneficiary>()
                    .WithMany()
                    .HasForeignKey(link => link.BeneficiaryId)
                    .OnDelete(DeleteBehavior.Cascade);
            });

            modelBuilder.Entity<VariableExpense>(entity =>
            {
                entity.Property(expense => expense.Id).ValueGeneratedNever();
                entity.HasIndex(expense => expense.Date);
                entity.HasOne<Beneficiary>()
                    .WithMany()
                    .HasForeignKey(expense => expense.BeneficiaryId)
                    .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne<Beneficiary>()
                    .WithMany()
                    .HasForeignKey(expense => expense.OwnBeneficiaryId)
                    .OnDelete(DeleteBehavior.SetNull);
                entity.HasOne<ExpenseCategory>()
                    .WithMany()
                    .HasForeignKey(expense => expense.CategoryId)
                    .OnDelete(DeleteBehavior.SetNull);
            });

            modelBuilder.Entity<Saving>(entity =>
            {
                entity.Property(saving => saving.Id).ValueGeneratedNever();
                entity.Property(saving => saving.PeriodUnit).HasConversion<string>();
                entity.Property(saving => saving.Type).HasConversion<string>();
            });
        }
    }
}
