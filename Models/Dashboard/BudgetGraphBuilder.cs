namespace PersFinanceManager.Models.Dashboard
{
    /// <summary>
    /// Creates the <see cref="BudgetGraph"/>. The income streams are combined to the total income, which is then split
    /// into everything it is used for. Only the focused part is split further.
    /// </summary>
    public sealed class BudgetGraphBuilder
    {
        /// <summary>
        /// Smaller amounts are not displayed, as they are only caused by rounding.
        /// </summary>
        private const decimal MIN_YEARLY_AMOUNT = 0.01m;

        /// <summary>
        /// Maximum number of items in a column. If there are more, the smallest ones are combined.
        /// </summary>
        private const int MAX_ITEMS = 9;

        private static readonly BudgetNodeKey _income = new(BudgetNodeType.Income);
        private static readonly BudgetNodeKey _shortfall = new(BudgetNodeType.Shortfall);
        private static readonly BudgetNodeKey _expenses = new(BudgetNodeType.Expenses);
        private static readonly BudgetNodeKey _staticExpenses = new(BudgetNodeType.StaticExpenses);
        private static readonly BudgetNodeKey _variableExpenses = new(BudgetNodeType.VariableExpenses);
        private static readonly BudgetNodeKey _savings = new(BudgetNodeType.Savings);
        private static readonly BudgetNodeKey _other = new(BudgetNodeType.Other);
        private static readonly BudgetNodeKey _otherCategories = new(BudgetNodeType.OtherCategories);

        private readonly BudgetDetails _details;
        private readonly Budget _budget;
        private readonly BudgetNodeKey? _focus;
        private readonly bool _showAll;
        private readonly Dictionary<Guid, ExpenseCategory> _categories;
        private readonly List<BudgetNode> _nodes = [];
        private readonly List<BudgetFlow> _flows = [];

        private BudgetGraphBuilder(BudgetDetails details, BudgetNodeKey? focus, bool showAll)
        {
            _details = details;
            _budget = details.Budget;
            _focus = focus;
            _showAll = showAll;
            _categories = details.Categories.ToDictionary(category => category.Id);
        }

        //   ---   Public Methods   ---

        /// <summary>
        /// Creates the graph. Parts without an amount are not included.
        /// </summary>
        /// <param name="details">The displayed data.</param>
        /// <param name="focus">
        /// The part that is displayed in detail (see <see cref="BudgetNavigation.CanFocus"/>), or <see langword="null"/>
        /// for the overview.
        /// </param>
        /// <param name="showAll">Whether all items are displayed instead of combining the smallest ones.</param>
        public static BudgetGraph Create(BudgetDetails details, BudgetNodeKey? focus = null, bool showAll = false)
            => new BudgetGraphBuilder(details, focus, showAll).Create();

        //   ---   Private Methods   ---

        private BudgetGraph Create()
        {
            if (_focus is { Type: BudgetNodeType.Category } category)
            {
                AddCategory(category.Id);
            }
            else
            {
                int column = _focus is null ? AddIncomeStreams(0) : 0;
                column = AddUses(column);

                if (_focus?.Type == BudgetNodeType.Savings)
                    AddSavings(column);
                else
                    AddExpenses(column);
            }

            return new BudgetGraph(_nodes, _flows, _budget.Income);
        }

        /// <summary>
        /// Adds the income streams, starting with the largest one.
        /// </summary>
        /// <returns>The next free column.</returns>
        private int AddIncomeStreams(int column)
        {
            List<BudgetItem> streams = [.. _details.IncomeStreams
                .Select(stream => new BudgetItem(
                    new BudgetNodeKey(BudgetNodeType.IncomeStream, stream.Id), _income, stream.GetYearlyBalance(),
                    stream.ColorIndex, stream.Name))
                .Where(item => item.YearlyAmount >= MIN_YEARLY_AMOUNT)];

            AddItems(streams, column, isSource: true);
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
                new(_savings, column + 1, _budget.Savings, (int)ItemColor.Aqua),
                new(new(BudgetNodeType.Investments), column + 1, _budget.Investments, (int)ItemColor.Yellow),
                .. losses.Select(stream => new BudgetNode(
                    new(BudgetNodeType.IncomeStream, stream.Id), column + 1, -stream.GetYearlyBalance(), stream.ColorIndex,
                    stream.Name))
            ];

            decimal used = uses.Sum(use => use.YearlyAmount);

            AddNode(new BudgetNode(_income, column, income, (int)ItemColor.Blue));
            AddNode(new BudgetNode(_shortfall, column, used - income, (int)ItemColor.Red));
            uses.Add(new(new(BudgetNodeType.Leftover), column + 1, income - used, BreakdownItem.NO_COLOR_INDEX));

            decimal remainingIncome = income;

            foreach (BudgetNode use in uses)
            {
                decimal covered = Math.Clamp(use.YearlyAmount, 0m, remainingIncome);
                remainingIncome -= covered;

                AddNode(use);
                AddFlow(_income, use.Key, covered);
                AddFlow(_shortfall, use.Key, use.YearlyAmount - covered);
            }

            return column + 2;
        }

        private void AddSavings(int column)
            => AddItems(
                [.. _details.Savings.Select(saving => new BudgetItem(
                    new BudgetNodeKey(BudgetNodeType.Saving, saving.Id), _savings, saving.GetYearlyBalance(), saving.ColorIndex,
                    saving.Name))],
                column);

        /// <summary>
        /// Splits the expenses into static and variable ones, and the focused part of them further.
        /// </summary>
        private void AddExpenses(int column)
        {
            AddExpenseTypes(column, _budget.StaticExpenses, _budget.VariableExpenses);
            AddFlow(_expenses, _staticExpenses, _budget.StaticExpenses);
            AddFlow(_expenses, _variableExpenses, _budget.VariableExpenses);

            column++;

            switch (_focus?.Type)
            {
                case BudgetNodeType.Expenses:
                    AddItems([.. CreateStaticCategories(), .. CreateVariableCategories()], column);
                    break;

                case BudgetNodeType.StaticExpenses:
                    AddItems(CreateStaticCategories(), column);
                    AddItems(CreateStaticExpenses(_details.StaticExpenses, GetVisibleCategory), column + 1);
                    break;

                case BudgetNodeType.VariableExpenses:
                    AddItems(CreateBeneficiaries(_details.VariableExpenses, _variableExpenses), column);
                    break;
            }
        }

        /// <summary>
        /// Adds a category with all of its expenses.
        /// </summary>
        private void AddCategory(Guid id)
        {
            BudgetNodeKey key = new(BudgetNodeType.Category, id);
            List<BudgetItem> parts = [.. CreateStaticCategories(), .. CreateVariableCategories()];

            parts.RemoveAll(part => part.Key != key);

            AddExpenseTypes(
                0,
                parts.Where(part => part.Parent == _staticExpenses).Sum(part => part.YearlyAmount),
                parts.Where(part => part.Parent == _variableExpenses).Sum(part => part.YearlyAmount));

            AddItems(parts, 1);
            AddItems(
                [
                    .. CreateStaticExpenses(
                        _details.StaticExpenses.Where(expense => GetCategoryKey(expense.CategoryId) == key), _ => key),
                    .. CreateBeneficiaries(
                        _details.VariableExpenses.Where(expense => GetCategoryKey(expense.CategoryId) == key), key)
                ],
                2);
        }

        private void AddExpenseTypes(int column, decimal staticAmount, decimal variableAmount)
        {
            AddNode(new BudgetNode(_staticExpenses, column, staticAmount, (int)ItemColor.Magenta));
            AddNode(new BudgetNode(_variableExpenses, column, variableAmount, (int)ItemColor.Violet));
        }

        private IReadOnlyList<BudgetItem> CreateStaticCategories()
            => [.. _details.StaticExpenses
                .GroupBy(expense => GetCategoryKey(expense.CategoryId))
                .Select(group => CreateCategory(
                    group.Key, _staticExpenses, -group.Sum(expense => expense.GetYearlyBalance())))];

        private IReadOnlyList<BudgetItem> CreateVariableCategories()
            => [.. _details.VariableExpenses
                .GroupBy(expense => GetCategoryKey(expense.CategoryId))
                .Select(group => CreateCategory(group.Key, _variableExpenses, _details.GetYearlyAverage(group)))];

        private BudgetItem CreateCategory(BudgetNodeKey key, BudgetNodeKey parent, decimal yearlyAmount)
        {
            ExpenseCategory? category = _categories.GetValueOrDefault(key.Id);

            return new BudgetItem(
                key, parent, yearlyAmount, GetColorIndex(key), category?.Name, category?.Icon ?? ItemIcon.None);
        }

        private IReadOnlyList<BudgetItem> CreateStaticExpenses(
            IEnumerable<StaticExpense> expenses, Func<BudgetNodeKey, BudgetNodeKey> getParent)
            => [.. expenses
                .Select(expense => (Expense: expense, Category: GetCategoryKey(expense.CategoryId)))
                .Select(item => new BudgetItem(
                    new BudgetNodeKey(BudgetNodeType.StaticExpense, item.Expense.Id), getParent(item.Category),
                    -item.Expense.GetYearlyBalance(), GetColorIndex(item.Category), item.Expense.Name))];

        /// <summary>
        /// Combines variable expenses by beneficiary. Each one has the color of the category most is spent for.
        /// </summary>
        private IReadOnlyList<BudgetItem> CreateBeneficiaries(IEnumerable<CountedExpense> expenses, BudgetNodeKey parent)
            => [.. expenses
                .GroupBy(expense => expense.Beneficiary?.Id ?? Guid.Empty)
                .Select(group => new BudgetItem(
                    new BudgetNodeKey(BudgetNodeType.Beneficiary, group.Key), parent, _details.GetYearlyAverage(group),
                    GetColorIndex(group
                        .GroupBy(expense => GetCategoryKey(expense.CategoryId))
                        .MaxBy(category => category.Sum(expense => expense.Amount))!.Key),
                    group.First().Beneficiary?.Name))];

        /// <summary>
        /// Gets the key of a category, which has an empty id if there is none or if it doesn't exist anymore.
        /// </summary>
        private BudgetNodeKey GetCategoryKey(Guid? id)
            => new(BudgetNodeType.Category, id is Guid categoryId && _categories.ContainsKey(categoryId) ? categoryId : Guid.Empty);

        /// <summary>
        /// Gets the node of a category, or the one it was combined into.
        /// </summary>
        private BudgetNodeKey GetVisibleCategory(BudgetNodeKey key)
            => _nodes.Exists(node => node.Key == key) ? key : _otherCategories;

        private int GetColorIndex(BudgetNodeKey category)
            => _categories.GetValueOrDefault(category.Id)?.ColorIndex ?? BreakdownItem.NO_COLOR_INDEX;

        /// <summary>
        /// Adds a column of items and connects them to their parents. Items with several parents are only displayed once.
        /// </summary>
        /// <param name="items">The items to add.</param>
        /// <param name="column">The column of the items.</param>
        /// <param name="isSource">Whether the money goes from the items to their parents instead.</param>
        private void AddItems(IReadOnlyList<BudgetItem> items, int column, bool isSource = false)
        {
            // The items are in the same order as their parents, so the flows don't cross.
            List<BudgetNodeKey> parents = [.. _nodes.Select(node => node.Key)];

            List<(BudgetItem Item, decimal YearlyAmount)> groups = [.. items
                .GroupBy(item => item.Key)
                .Select(group => (Item: group.First(), YearlyAmount: group.Sum(item => item.YearlyAmount)))
                .Where(group => group.YearlyAmount >= MIN_YEARLY_AMOUNT)
                .OrderByDescending(group => group.YearlyAmount)];

            int visibleCount = _showAll || groups.Count <= MAX_ITEMS ? groups.Count : MAX_ITEMS - 1;
            HashSet<BudgetNodeKey> hidden = [.. groups.Skip(visibleCount).Select(group => group.Item.Key)];

            // Items with several parents are sorted by amount only.
            bool hasSharedItems = items.GroupBy(item => item.Key).Any(group => group.Count() > 1);

            foreach ((BudgetItem item, decimal yearlyAmount) in groups
                .Take(visibleCount)
                .OrderBy(group => hasSharedItems ? 0 : parents.IndexOf(group.Item.Parent)))
            {
                AddNode(new BudgetNode(item.Key, column, yearlyAmount, item.ColorIndex, item.Name, item.Icon));
            }

            BudgetNodeKey other = items.Any(item => item.Key.Type == BudgetNodeType.Category) ? _otherCategories : _other;

            if (hidden.Count > 0)
            {
                AddNode(new BudgetNode(
                    other, column, groups.Skip(visibleCount).Sum(group => group.YearlyAmount), BreakdownItem.NO_COLOR_INDEX,
                    ItemCount: hidden.Count));
            }

            foreach (IGrouping<(BudgetNodeKey Key, BudgetNodeKey Parent), BudgetItem> flow in items
                .Where(item => hidden.Contains(item.Key) || _nodes.Exists(node => node.Key == item.Key))
                .GroupBy(item => (hidden.Contains(item.Key) ? other : item.Key, item.Parent)))
            {
                AddFlow(
                    isSource ? flow.Key.Key : flow.Key.Parent,
                    isSource ? flow.Key.Parent : flow.Key.Key,
                    flow.Sum(item => item.YearlyAmount));
            }
        }

        private void AddNode(BudgetNode node)
        {
            if (node.YearlyAmount < MIN_YEARLY_AMOUNT)
                return;

            bool isExpandable = node.Key.Type is BudgetNodeType.Other or BudgetNodeType.OtherCategories
                || (BudgetNavigation.CanFocus(node.Key.Type) && node.Key != _focus);

            _nodes.Add(node with { IsExpandable = isExpandable });
        }

        private void AddFlow(BudgetNodeKey source, BudgetNodeKey target, decimal yearlyAmount)
        {
            if (yearlyAmount >= MIN_YEARLY_AMOUNT)
                _flows.Add(new BudgetFlow(source, target, yearlyAmount));
        }
    }
}
