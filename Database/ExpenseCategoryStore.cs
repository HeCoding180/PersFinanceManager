using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Loads and saves the expense categories.
    /// </summary>
    internal static class ExpenseCategoryStore
    {
        /// <summary>
        /// Loads all expense categories in display order.
        /// </summary>
        public static Task<List<ExpenseCategory>> LoadAsync()
            => DatabaseQueue.RunAsync(context => context.ExpenseCategories
                .AsNoTracking()
                .OrderBy(category => category.SortOrder)
                .ToListAsync());

        /// <summary>
        /// Adds or updates expense categories.
        /// </summary>
        public static Task SaveAsync(params ExpenseCategory[] categories)
            => DatabaseQueue.RunAsync(async context =>
            {
                foreach (ExpenseCategory category in categories)
                {
                    ExpenseCategory? existing = await context.ExpenseCategories.FindAsync(category.Id);

                    if (existing is null)
                        context.Add(category);
                    else
                        context.Entry(existing).CurrentValues.SetValues(category);
                }

                return await context.SaveChangesAsync();
            });

        /// <summary>
        /// Deletes a category. Expenses in this category are kept without one.
        /// </summary>
        public static Task DeleteAsync(Guid id)
            => DatabaseQueue.RunAsync(context => context.ExpenseCategories
                .Where(category => category.Id == id)
                .ExecuteDeleteAsync());
    }
}
