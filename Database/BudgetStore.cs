using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;

namespace PersFinanceManager.Database
{
    /// <summary>
    /// Calculates the budget from the saved data.
    /// </summary>
    internal static class BudgetStore
    {
        /// <summary>
        /// Loads the income and everything it is used for.
        /// </summary>
        /// <param name="today">The current date.</param>
        public static Task<Budget> LoadAsync(DateOnly today)
            => DatabaseQueue.RunAsync(async context =>
            {
                List<IncomeStream> incomes = await context.IncomeStreams
                    .AsNoTracking()
                    .Include(stream => stream.Deductions)
                    .ToListAsync();
                List<StaticExpense> staticExpenses = await context.StaticExpenses.AsNoTracking().ToListAsync();
                var variableExpenses = await context.VariableExpenses
                    .Select(expense => new { expense.Date, expense.Amount })
                    .ToListAsync();
                List<Saving> savings = await context.Savings.AsNoTracking().ToListAsync();

                // There are no investments yet. Set Budget.Investments here once they can be added.
                return new Budget
                {
                    Income = incomes.Sum(income => income.GetYearlyBalance()),
                    StaticExpenses = -staticExpenses.Sum(expense => expense.GetYearlyBalance()),
                    VariableExpenses = TimeUnitExtensions.MONTHS_PER_YEAR * VariableExpenseAverage.GetMonthlyAmount(
                        variableExpenses.ConvertAll(expense => (expense.Date, expense.Amount)), today),
                    Savings = savings.Sum(saving => saving.GetYearlyBalance())
                };
            });
    }
}
