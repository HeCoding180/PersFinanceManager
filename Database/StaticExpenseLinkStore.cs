using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Loads and saves the links between payments and static expenses.
    /// </summary>
    internal static class StaticExpenseLinkStore
    {
        /// <summary>
        /// Loads all links.
        /// </summary>
        public static Task<List<StaticExpenseLink>> LoadAsync()
            => DatabaseQueue.RunAsync(context => context.StaticExpenseLinks.AsNoTracking().ToListAsync());

        /// <summary>
        /// Adds a link.
        /// </summary>
        public static Task AddAsync(StaticExpenseLink link)
            => DatabaseQueue.RunAsync(context =>
            {
                context.Add(link);
                return context.SaveChangesAsync();
            });

        /// <summary>
        /// Deletes a link. Its payments count as variable expenses again.
        /// </summary>
        public static Task DeleteAsync(Guid id)
            => DatabaseQueue.RunAsync(context => context.StaticExpenseLinks
                .Where(link => link.Id == id)
                .ExecuteDeleteAsync());
    }
}
