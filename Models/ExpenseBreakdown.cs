namespace PersFinanceManager.Models
{
    /// <summary>
    /// Splits expenses by category.
    /// </summary>
    public static class ExpenseBreakdown
    {
        /// <summary>
        /// Id of the part that contains the expenses without a category.
        /// </summary>
        public static readonly Guid UncategorizedId = new("6f0c2f3e-5d0b-4c55-9a53-0e1f5a7c9d21");

        /// <summary>
        /// Calculates how much was spent per category. The largest category comes first, and categories
        /// without expenses are not included.
        /// </summary>
        /// <param name="expenses">Category and amount of each expense. The amounts are positive.</param>
        /// <param name="categories">All categories. Their order is used for equal amounts.</param>
        /// <param name="uncategorizedName">Name of the last part, which contains the expenses without a category.</param>
        /// <param name="monthCount">Number of months the amounts are divided by.</param>
        public static IReadOnlyList<BreakdownItem> Create(
            IEnumerable<(Guid? CategoryId, decimal Amount)> expenses,
            IReadOnlyList<ExpenseCategory> categories,
            string uncategorizedName,
            int monthCount = 1)
        {
            HashSet<Guid> knownCategories = [.. categories.Select(category => category.Id)];

            Dictionary<Guid, decimal> amounts = expenses
                .GroupBy(expense => expense.CategoryId is Guid id && knownCategories.Contains(id) ? id : UncategorizedId)
                .ToDictionary(group => group.Key, group => group.Sum(expense => expense.Amount));

            decimal total = amounts.Values.Sum();

            return categories
                .OrderByDescending(category => amounts.GetValueOrDefault(category.Id))
                .Select(category => (category.Id, category.Name, category.ColorIndex, category.Icon))
                .Append((Id: UncategorizedId, Name: uncategorizedName, ColorIndex: BreakdownItem.NO_COLOR_INDEX, Icon: ItemIcon.None))
                .Where(part => amounts.GetValueOrDefault(part.Id) > 0)
                .Select(part => new BreakdownItem(
                    part.Id, part.Name, part.ColorIndex, (double)(amounts[part.Id] / total), -amounts[part.Id] / monthCount, null,
                    part.Icon))
                .ToList();
        }
    }
}
