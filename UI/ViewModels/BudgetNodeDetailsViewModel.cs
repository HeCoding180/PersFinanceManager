using PersFinanceManager.Models;
using PersFinanceManager.Models.Dashboard;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the details of the selected part of the dashboard.
    /// </summary>
    public sealed class BudgetNodeDetailsViewModel
    {
        private const int MONTH_COUNT = 12;

        private readonly BudgetDetails _details;
        private readonly List<DetailFact> _facts = [];

        /// <param name="node">The selected node.</param>
        /// <param name="graph">The graph that contains the node.</param>
        /// <param name="details">The data the graph was created from.</param>
        /// <param name="focus">The part the graph focuses on, or <see langword="null"/> for the overview.</param>
        public BudgetNodeDetailsViewModel(BudgetNode node, BudgetGraph graph, BudgetDetails details, BudgetNodeKey? focus)
        {
            _details = details;
            Node = node;

            AddFact("Monthly", AmountFormatter.Format(node.MonthlyAmount));
            AddFact("Yearly", AmountFormatter.Format(node.YearlyAmount));

            if (node.Key.Type != BudgetNodeType.Income && graph.GetIncomeShare(node) is double share)
                AddFact("Share", share.ToString("P1"));

            switch (node.Key.Type)
            {
                case BudgetNodeType.IncomeStream:
                    AddIncomeStream(details.IncomeStreams.First(stream => stream.Id == node.Key.Id));
                    break;
                case BudgetNodeType.StaticExpense:
                    AddStaticExpense(details.StaticExpenses.First(expense => expense.Id == node.Key.Id));
                    break;
                case BudgetNodeType.Saving:
                    AddSaving(details.Savings.First(saving => saving.Id == node.Key.Id));
                    break;
            }

            IReadOnlyList<CountedExpense> expenses = details.GetVariableExpenses(node.Key, focus);
            Months = details.GetMonthlyAmounts(expenses, MONTH_COUNT);
            MonthlyAverage = details.GetYearlyAverage(expenses) / TimeUnitExtensions.MONTHS_PER_YEAR;

            if (expenses.Count > 0)
                AddVariableExpenses(expenses);
        }

        //   ---   Properties   ---

        /// <summary>
        /// Gets the selected node.
        /// </summary>
        public BudgetNode Node { get; }

        public string Name => BudgetNodeFormatter.GetName(Node);

        public IReadOnlyList<DetailFact> Facts => _facts;

        /// <summary>
        /// Gets the variable expenses of the last months in chronological order.
        /// </summary>
        public IReadOnlyList<MonthlyAmount> Months { get; }

        public decimal MonthlyAverage { get; }

        public bool HasMonths => Months.Count > 0;

        /// <summary>
        /// Gets how much of the target amount of a saving is reached (0 to 1).
        /// </summary>
        public double TargetProgress { get; private set; }

        public bool HasTarget { get; private set; }

        /// <summary>
        /// Gets the amount of a saving without a target over time.
        /// </summary>
        public IReadOnlyList<SavingProgress> Progression { get; private set; } = [];

        public bool HasProgression => Progression.Count > 0;

        //   ---   Private Methods   ---

        private void AddIncomeStream(IncomeStream stream)
        {
            AddPeriod(stream);

            decimal deductions = stream.Deductions.Sum(deduction => deduction.GetAmount(stream.Amount));

            if (deductions != 0)
                AddFact("Deductions", AmountFormatter.Format(deductions));
        }

        private void AddStaticExpense(StaticExpense expense)
        {
            AddPeriod(expense);
            AddCategory(expense.CategoryId);

            if (expense.GetNextDueDate(DateOnly.FromDateTime(DateTime.Today)) is DateOnly date)
                AddFact("NextDue", date.ToString("d"));
        }

        private void AddSaving(Saving saving)
        {
            AddPeriod(saving);
            AddFact("Saved", AmountFormatter.Format(saving.SavedAmount));

            if (saving.Type == SavingType.Endless)
            {
                Progression = saving.GetProgression(SavingViewModel.PROGRESSION_STEP_COUNT);
            }
            else if (saving.TargetAmount > 0)
            {
                AddFact("Target", AmountFormatter.Format(saving.TargetAmount));
                AddFact("TargetTime", SavingTargetFormatter.Format(saving));
                TargetProgress = (double)Math.Clamp(saving.SavedAmount / saving.TargetAmount, 0m, 1m);
                HasTarget = true;
            }
        }

        private void AddVariableExpenses(IReadOnlyList<CountedExpense> expenses)
        {
            if (Node.Key.Type == BudgetNodeType.Beneficiary)
            {
                // Expenses of the same beneficiary can have different categories.
                if (expenses.Select(expense => _details.GetCategoryId(expense.CategoryId)).Distinct().Count() == 1)
                    AddCategory(expenses[0].CategoryId);

                AddFact("LastPayment", expenses.Max(expense => expense.Date).ToString("d"));
            }

            if (Months.LastOrDefault(month => month.IsInAverage) is MonthlyAmount month && MonthlyAverage > 0)
            {
                // Rounded to whole percents, as they are displayed.
                decimal difference = decimal.Round(month.Amount / MonthlyAverage - 1, 2, MidpointRounding.AwayFromZero);
                string text = GetString(difference switch
                {
                    < 0 => "BelowAverage",
                    > 0 => "AboveAverage",
                    _ => "EqualToAverage"
                });
                string monthText = ExpenseDateFormatter.FormatMonth(month.Month);

                // The other amounts of these nodes also contain the static expenses.
                if (Node.Key.Type is BudgetNodeType.Expenses or BudgetNodeType.Category)
                    monthText = string.Format(GetString("VariableMonth"), monthText);

                _facts.Add(new DetailFact(monthText, AmountFormatter.Format(month.Amount)));
                AddFact("AverageComparison", string.Format(text, Math.Abs(difference).ToString("P0")));
            }
        }

        private void AddPeriod(RecurringItem item)
        {
            // Monthly items without deductions would show the same amount twice.
            if (AmountFormatter.Round(item.Amount) != AmountFormatter.Round(Node.MonthlyAmount))
                AddFact("Amount", AmountFormatter.Format(item.Amount));

            AddFact("Period", PeriodFormatter.Format(item));
        }

        private void AddCategory(Guid? id)
        {
            if (_details.Categories.FirstOrDefault(category => category.Id == id) is ExpenseCategory category)
                AddFact("Category", category.Name);
        }

        private void AddFact(string label, string value) => _facts.Add(new DetailFact(GetString(label), value));

        private static string GetString(string name) => ResourceManager.GetString($"BudgetNodeDetailsView/{name}");
    }
}
