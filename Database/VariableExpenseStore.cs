using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Loads and saves the variable expenses and their beneficiaries.
    /// </summary>
    internal static class VariableExpenseStore
    {
        /// <summary>
        /// Loads all variable expenses, starting with the newest one.
        /// </summary>
        public static Task<List<VariableExpense>> LoadAsync()
            => DatabaseQueue.RunAsync(context => context.VariableExpenses
                .AsNoTracking()
                .OrderByDescending(expense => expense.Date)
                .ThenByDescending(expense => expense.Time)
                .ToListAsync());

        /// <summary>
        /// Loads all beneficiaries.
        /// </summary>
        public static Task<List<Beneficiary>> LoadBeneficiariesAsync()
            => DatabaseQueue.RunAsync(context => context.Beneficiaries.AsNoTracking().ToListAsync());

        /// <summary>
        /// Adds expenses and their new beneficiaries. If this fails, nothing is added.
        /// </summary>
        public static Task AddAsync(IReadOnlyCollection<Beneficiary> newBeneficiaries, IReadOnlyCollection<VariableExpense> expenses)
            => DatabaseQueue.RunAsync(context =>
            {
                context.AddRange(newBeneficiaries);
                context.AddRange(expenses);
                return context.SaveChangesAsync();
            });

        /// <summary>
        /// Updates an existing expense and optionally its beneficiary.
        /// </summary>
        public static Task UpdateAsync(VariableExpense expense, Beneficiary? beneficiary = null)
            => DatabaseQueue.RunAsync(context =>
            {
                context.Update(expense);

                if (beneficiary is not null)
                    context.Update(beneficiary);

                return context.SaveChangesAsync();
            });

        /// <summary>
        /// Updates an existing expense whose beneficiary was changed.
        /// </summary>
        /// <param name="expense">The expense to update.</param>
        /// <param name="newBeneficiary">The beneficiary of the expense if it doesn't exist yet.</param>
        public static Task UpdateBeneficiaryAsync(VariableExpense expense, Beneficiary? newBeneficiary)
            => DatabaseQueue.RunAsync(context =>
            {
                if (newBeneficiary is not null)
                    context.Add(newBeneficiary);

                context.Update(expense);
                return context.SaveChangesAsync();
            });

        /// <summary>
        /// Deletes an expense.
        /// </summary>
        public static Task DeleteAsync(Guid id)
            => DatabaseQueue.RunAsync(context => context.VariableExpenses
                .Where(expense => expense.Id == id)
                .ExecuteDeleteAsync());

        /// <summary>
        /// Deletes all expenses of a month. The beneficiaries are kept, so their categories are used again for new expenses.
        /// </summary>
        /// <param name="month">The first day of the month.</param>
        public static Task DeleteMonthAsync(DateOnly month)
        {
            DateOnly nextMonth = month.AddMonths(1);

            return DatabaseQueue.RunAsync(context => context.VariableExpenses
                .Where(expense => expense.Date >= month && expense.Date < nextMonth)
                .ExecuteDeleteAsync());
        }
    }
}
