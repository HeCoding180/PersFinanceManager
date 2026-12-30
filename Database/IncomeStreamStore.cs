using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Loads and saves the income streams.
    /// </summary>
    internal static class IncomeStreamStore
    {
        //   ---   Public Methods   ---

        /// <summary>
        /// Loads all income streams and their deductions in display order.
        /// </summary>
        public static Task<List<IncomeStream>> LoadAsync()
            => DatabaseQueue.RunAsync(context => context.IncomeStreams
                .AsNoTracking()
                .Include(stream => stream.Deductions.OrderBy(deduction => deduction.SortOrder))
                .OrderBy(stream => stream.SortOrder)
                .ToListAsync());

        /// <summary>
        /// Adds or updates income streams, including their deductions.
        /// </summary>
        public static Task SaveAsync(params IncomeStream[] streams)
            => DatabaseQueue.RunAsync(async context =>
            {
                foreach (IncomeStream stream in streams)
                    await AddOrUpdateAsync(context, stream);

                return await context.SaveChangesAsync();
            });

        /// <summary>
        /// Deletes an income stream and its deductions.
        /// </summary>
        public static Task DeleteAsync(Guid id)
            => DatabaseQueue.RunAsync(context => context.IncomeStreams
                .Where(stream => stream.Id == id)
                .ExecuteDeleteAsync());

        //   ---   Private Methods   ---

        private static async Task AddOrUpdateAsync(AppDbContext context, IncomeStream stream)
        {
            IncomeStream? existing = await context.IncomeStreams
                .Include(entity => entity.Deductions)
                .SingleOrDefaultAsync(entity => entity.Id == stream.Id);

            if (existing is null)
            {
                context.Add(stream);
                return;
            }

            context.Entry(existing).CurrentValues.SetValues(stream);

            foreach (IncomeDeduction deduction in existing.Deductions.ToList())
            {
                if (!stream.Deductions.Exists(other => other.Id == deduction.Id))
                    context.Remove(deduction);
            }

            foreach (IncomeDeduction deduction in stream.Deductions)
            {
                IncomeDeduction? existingDeduction = existing.Deductions.Find(other => other.Id == deduction.Id);

                if (existingDeduction is null)
                    context.Add(deduction);
                else
                    context.Entry(existingDeduction).CurrentValues.SetValues(deduction);
            }
        }
    }
}
