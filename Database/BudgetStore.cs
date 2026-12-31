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
                List<VariableExpense> variableExpenses = await context.VariableExpenses.AsNoTracking().ToListAsync();
                List<PaymentLink> links =
                [
                    .. await context.StaticExpenseLinks.AsNoTracking().ToListAsync(),
                    .. await context.SavingLinks.AsNoTracking().ToListAsync()
                ];
                ExpenseClassifier classifier = new(
                    await context.Beneficiaries.AsNoTracking().ToListAsync(),
                    await context.BeneficiaryRules.AsNoTracking().ToListAsync(),
                    links);
                List<Saving> savings = await context.Savings.AsNoTracking().ToListAsync();

                // There are no investments yet. Set Budget.Investments here once they can be added.
                return new Budget
                {
                    Income = incomes.Sum(income => income.GetYearlyBalance()),
                    StaticExpenses = -staticExpenses.Sum(expense => expense.GetYearlyBalance()),
                    VariableExpenses = TimeUnitExtensions.MONTHS_PER_YEAR * VariableExpenseAverage.GetMonthlyAmount(
                        variableExpenses
                            .Where(expense => !classifier.IsLinked(expense))
                            .Select(expense => (expense.Date, expense.Amount))
                            .ToList(),
                        today),
                    Savings = savings.Sum(saving => saving.GetYearlyBalance())
                };
            });
    }
}
