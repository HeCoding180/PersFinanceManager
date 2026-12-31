using PersFinanceManager.Models;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// Displays the amount spent for a category.
    /// </summary>
    public sealed partial class CategoryAmountViewModel(BreakdownItem item)
    {
        public string Name { get; } = item.Name;

        public int ColorIndex { get; } = item.ColorIndex;

        public ItemIcon Icon { get; } = item.Icon;

        public string Balance { get; } = AmountFormatter.Format(item.MonthlyAmount);
    }
}
