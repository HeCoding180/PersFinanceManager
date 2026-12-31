using Microsoft.EntityFrameworkCore;
using PersFinanceManager.Models;
using PersFinanceManager.Models.Dashboard;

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
        public static async Task<Budget> LoadAsync(DateOnly today) => (await LoadDetailsAsync(today)).Budget;

        /// <summary>
        /// Loads everything the budget is calculated from.
        /// </summary>
        /// <param name="today">The current date.</param>
        public static Task<BudgetDetails> LoadDetailsAsync(DateOnly today)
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

                List<CountedExpense> countedExpenses = [.. variableExpenses
                    .Where(expense => !classifier.IsLinked(expense))
                    .Select(expense => (Expense: expense, Beneficiary: classifier.GetBeneficiary(expense)))
                    .Select(item => new CountedExpense(
                        item.Beneficiary,
                        item.Expense.GetEffectiveCategoryId(item.Beneficiary),
                        item.Expense.Date,
                        item.Expense.Amount))];

                return new BudgetDetails
                {
                    IncomeStreams = incomes,
                    StaticExpenses = staticExpenses,
                    Savings = savings,
                    VariableExpenses = countedExpenses,
                    VariableMonths = VariableExpenseAverage.SelectMonths(
                        countedExpenses.Select(expense => VariableExpenseAverage.GetMonth(expense.Date)), today),
                    Categories = await context.ExpenseCategories.AsNoTracking().ToListAsync()
                };
            });
    }
}
