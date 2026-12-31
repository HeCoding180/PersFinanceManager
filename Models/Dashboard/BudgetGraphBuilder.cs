namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// Creates the <see cref="BudgetGraph"/>. The income streams are combined to the total income, which is then split
    /// into everything it is used for.
    /// </summary>
    public sealed class BudgetGraphBuilder
    {
        /// <summary>
        /// Smaller amounts are not displayed, as they are only caused by rounding.
        /// </summary>
        private const decimal MIN_YEARLY_AMOUNT = 0.01m;

        private static readonly BudgetNodeKey _income = new(BudgetNodeType.Income);
        private static readonly BudgetNodeKey _shortfall = new(BudgetNodeType.Shortfall);
        private static readonly BudgetNodeKey _expenses = new(BudgetNodeType.Expenses);

        private readonly BudgetDetails _details;
        private readonly Budget _budget;
        private readonly List<BudgetNode> _nodes = [];
        private readonly List<BudgetFlow> _flows = [];

        private BudgetGraphBuilder(BudgetDetails details)
        {
            _details = details;
            _budget = details.Budget;
        }

        //   ---   Public Methods   ---

        /// <summary>
        /// Creates the graph. Parts without an amount are not included.
        /// </summary>
        public static BudgetGraph Create(BudgetDetails details) => new BudgetGraphBuilder(details).Create();

        //   ---   Private Methods   ---

        private BudgetGraph Create()
        {
            int column = AddIncomeStreams(0);
            column = AddUses(column);
            AddExpenseTypes(column);

            return new BudgetGraph(_nodes, _flows, _budget.Income);
        }

        /// <summary>
        /// Adds the income streams, starting with the largest one.
        /// </summary>
        /// <returns>The next free column.</returns>
        private int AddIncomeStreams(int column)
        {
            List<IncomeStream> streams = [.. _details.IncomeStreams
                .Where(stream => stream.GetYearlyBalance() > 0)
                .OrderByDescending(stream => stream.GetYearlyBalance())];

            foreach (IncomeStream stream in streams)
            {
                BudgetNodeKey key = new(BudgetNodeType.IncomeStream, stream.Id);

                AddNode(key, column, stream.GetYearlyBalance(), stream.ColorIndex, stream.Name);
                AddFlow(key, _income, stream.GetYearlyBalance());
            }

            return streams.Count > 0 ? column + 1 : column;
        }

        /// <summary>
        /// Adds the total income and splits it. If more is used than received, the income covers the expenses first and
        /// the rest comes from <see cref="BudgetNodeType.Shortfall"/>.
        /// </summary>
        /// <returns>The next free column.</returns>
        private int AddUses(int column)
        {
            // Streams with more deductions than income cost money, so they are on the other side of the total.
            List<IncomeStream> losses = [.. _details.IncomeStreams.Where(stream => stream.GetYearlyBalance() < 0)];
            decimal income = _budget.Income - losses.Sum(stream => stream.GetYearlyBalance());

            List<BudgetNode> uses =
            [
                new(_expenses, column + 1, _budget.Expenses, (int)ItemColor.Orange),
                new(new(BudgetNodeType.Savings), column + 1, _budget.Savings, (int)ItemColor.Aqua),
                new(new(BudgetNodeType.Investments), column + 1, _budget.Investments, (int)ItemColor.Yellow),
                .. losses.Select(stream => new BudgetNode(
                    new(BudgetNodeType.IncomeStream, stream.Id), column + 1, -stream.GetYearlyBalance(), stream.ColorIndex,
                    stream.Name))
            ];

            decimal used = uses.Sum(use => use.YearlyAmount);

            AddNode(_income, column, income, (int)ItemColor.Blue);
            AddNode(_shortfall, column, used - income, (int)ItemColor.Red);
            uses.Add(new(new(BudgetNodeType.Leftover), column + 1, income - used, BreakdownItem.NO_COLOR_INDEX));

            decimal remainingIncome = income;

            foreach (BudgetNode use in uses.Where(use => use.YearlyAmount >= MIN_YEARLY_AMOUNT))
            {
                decimal covered = Math.Min(use.YearlyAmount, remainingIncome);
                remainingIncome -= covered;

                _nodes.Add(use);
                AddFlow(_income, use.Key, covered);
                AddFlow(_shortfall, use.Key, use.YearlyAmount - covered);
            }

            return column + 2;
        }

        private void AddExpenseTypes(int column)
        {
            AddPart(_expenses, new(BudgetNodeType.StaticExpenses), column, _budget.StaticExpenses, (int)ItemColor.Magenta);
            AddPart(_expenses, new(BudgetNodeType.VariableExpenses), column, _budget.VariableExpenses, (int)ItemColor.Violet);
        }

        private void AddPart(BudgetNodeKey parent, BudgetNodeKey key, int column, decimal yearlyAmount, int colorIndex)
        {
            AddNode(key, column, yearlyAmount, colorIndex);
            AddFlow(parent, key, yearlyAmount);
        }

        private void AddNode(BudgetNodeKey key, int column, decimal yearlyAmount, int colorIndex, string? name = null)
        {
            if (yearlyAmount >= MIN_YEARLY_AMOUNT)
                _nodes.Add(new BudgetNode(key, column, yearlyAmount, colorIndex, name));
        }

        private void AddFlow(BudgetNodeKey source, BudgetNodeKey target, decimal yearlyAmount)
        {
            if (yearlyAmount >= MIN_YEARLY_AMOUNT)
                _flows.Add(new BudgetFlow(source, target, yearlyAmount));
        }
    }
}
