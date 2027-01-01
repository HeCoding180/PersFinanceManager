using PersFinanceManager.Models.Dashboard;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// A part of the dashboard the user can go back to.
    /// </summary>
    /// <param name="Name">The displayed name.</param>
    /// <param name="Focus">The part to focus on, or <see langword="null"/> for the overview.</param>
    public sealed record DashboardPathItem(string Name, BudgetNodeKey? Focus);
}
