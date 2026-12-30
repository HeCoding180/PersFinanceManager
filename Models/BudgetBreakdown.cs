namespace PersFinanceManager.Models
{
    /// <summary>
    /// Arranges the parts of a <see cref="Budget"/> as a stair.
    /// </summary>
    public static class BudgetBreakdown
    {
        /// <summary>
        /// Creates one step per <see cref="BudgetStepType"/>. The income starts on the left. Everything it is used for starts
        /// where the previous step ends, and the leftover fills the gap to the end of the income. If more money is used
        /// than received, the steps continue past the end of the income and the leftover covers the part that is too much.
        /// </summary>
        public static IReadOnlyList<BudgetStep> Create(Budget budget)
        {
            decimal expensesEnd = budget.Expenses;
            decimal savingsEnd = expensesEnd + budget.Savings;
            decimal investmentsEnd = savingsEnd + budget.Investments;

            // The income is negative if more is deducted than received.
            decimal minimum = Math.Min(0m, budget.Income);
            decimal range = Math.Max(budget.Income, investmentsEnd) - minimum;

            return new BudgetStep[]
            {
                CreateStep(BudgetStepType.Income, budget.Income, 0m, budget.Income),
                CreateStep(BudgetStepType.Expenses, -budget.Expenses, 0m, expensesEnd),
                CreateStep(BudgetStepType.Savings, -budget.Savings, expensesEnd, savingsEnd),
                CreateStep(BudgetStepType.Investments, -budget.Investments, savingsEnd, investmentsEnd),
                CreateStep(BudgetStepType.Leftover, budget.Leftover, investmentsEnd, budget.Income)
            };

            BudgetStep CreateStep(BudgetStepType type, decimal amount, decimal from, decimal to)
                => new(
                    type,
                    amount,
                    budget.Income > 0 ? (double)((type == BudgetStepType.Leftover ? amount : Math.Abs(amount)) / budget.Income) : null,
                    GetPosition(Math.Min(from, to)),
                    GetPosition(Math.Max(from, to)));

            double GetPosition(decimal amount) => range == 0 ? 0 : (double)((amount - minimum) / range);
        }
    }
}
