using PersFinanceManager.Models.Dashboard;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.Formatting
{
    /// <summary>
    /// Gets the names of the parts of a <see cref="BudgetGraph"/>.
    /// </summary>
    internal static class BudgetNodeFormatter
    {
        /// <summary>
        /// Gets the name of a node.
        /// </summary>
        public static string GetName(BudgetNode node)
            => node.Key.Type is BudgetNodeType.Other or BudgetNodeType.OtherCategories
                ? string.Format(GetName(node.Key.Type), node.ItemCount)
                : node.Name ?? GetName(node.Key.Type);

        /// <summary>
        /// Gets the name of a type, which is also used for nodes without their own name.
        /// </summary>
        public static string GetName(BudgetNodeType type)
            => type switch
            {
                BudgetNodeType.Category => ResourceManager.GetString("VariableExpensesView/Uncategorized"),
                BudgetNodeType.Other or BudgetNodeType.OtherCategories => ResourceManager.GetString("SankeyChart/Other"),
                _ => ResourceManager.GetString($"SankeyChart/{type}")
            };
    }
}
