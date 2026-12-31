using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Loads and saves the links between payments and what they belong to.
    /// </summary>
    internal static class PaymentLinkStore
    {
        /// <summary>
        /// Loads all links of a type.
        /// </summary>
        public static Task<List<TLink>> LoadAsync<TLink>() where TLink : PaymentLink
            => DatabaseQueue.RunAsync(context => context.Set<TLink>().AsNoTracking().ToListAsync());

        /// <summary>
        /// Adds a link.
        /// </summary>
        public static Task AddAsync(PaymentLink link)
            => DatabaseQueue.RunAsync(context =>
            {
                context.Add(link);
                return context.SaveChangesAsync();
            });

        /// <summary>
        /// Deletes a link. Its payments count as variable expenses again.
        /// </summary>
        public static Task DeleteAsync<TLink>(Guid id) where TLink : PaymentLink
            => DatabaseQueue.RunAsync(context => context.Set<TLink>()
                .Where(link => link.Id == id)
                .ExecuteDeleteAsync());
    }
}
