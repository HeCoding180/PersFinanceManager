using PersFinanceManager.Models.Dashboard;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Position of a <see cref="BudgetFlow"/> in the <see cref="SankeyChart"/>.
    /// </summary>
    /// <param name="Flow">The displayed flow.</param>
    /// <param name="StartX">Left end, at the right side of the source.</param>
    /// <param name="StartY">Top of the left end.</param>
    /// <param name="EndX">Right end, at the left side of the target.</param>
    /// <param name="EndY">Top of the right end.</param>
    /// <param name="Thickness">Height of both ends.</param>
    public sealed record SankeyFlowLayout(
        BudgetFlow Flow, double StartX, double StartY, double EndX, double EndY, double Thickness);
}
