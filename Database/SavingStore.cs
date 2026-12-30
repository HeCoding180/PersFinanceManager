using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Loads and saves the savings.
    /// </summary>
    internal static class SavingStore
    {
        /// <summary>
        /// Loads all savings in display order.
        /// </summary>
        public static Task<List<Saving>> LoadAsync()
            => DatabaseQueue.RunAsync(context => context.Savings
                .AsNoTracking()
                .OrderBy(saving => saving.SortOrder)
                .ToListAsync());

        /// <summary>
        /// Adds or updates savings.
        /// </summary>
        public static Task SaveAsync(params Saving[] savings)
            => DatabaseQueue.RunAsync(async context =>
            {
                foreach (Saving saving in savings)
                {
                    Saving? existing = await context.Savings.FindAsync(saving.Id);

                    if (existing is null)
                        context.Add(saving);
                    else
                        context.Entry(existing).CurrentValues.SetValues(saving);
                }

                return await context.SaveChangesAsync();
            });

        /// <summary>
        /// Deletes a saving.
        /// </summary>
        public static Task DeleteAsync(Guid id)
            => DatabaseQueue.RunAsync(context => context.Savings
                .Where(saving => saving.Id == id)
                .ExecuteDeleteAsync());
    }
}
