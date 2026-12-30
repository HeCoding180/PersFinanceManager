using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Loads and saves the static expenses.
    /// </summary>
    internal static class StaticExpenseStore
    {
        /// <summary>
        /// Loads all static expenses in display order.
        /// </summary>
        public static Task<List<StaticExpense>> LoadAsync()
            => DatabaseQueue.RunAsync(context => context.StaticExpenses
                .AsNoTracking()
                .OrderBy(expense => expense.SortOrder)
                .ToListAsync());

        /// <summary>
        /// Adds or updates static expenses.
        /// </summary>
        public static Task SaveAsync(params StaticExpense[] expenses)
            => DatabaseQueue.RunAsync(async context =>
            {
                foreach (StaticExpense expense in expenses)
                {
                    StaticExpense? existing = await context.StaticExpenses.FindAsync(expense.Id);

                    if (existing is null)
                        context.Add(expense);
                    else
                        context.Entry(existing).CurrentValues.SetValues(expense);
                }

                return await context.SaveChangesAsync();
            });

        /// <summary>
        /// Deletes a static expense.
        /// </summary>
        public static Task DeleteAsync(Guid id)
            => DatabaseQueue.RunAsync(context => context.StaticExpenses
                .Where(expense => expense.Id == id)
                .ExecuteDeleteAsync());
    }
}
