using PersFinanceManager.Models.Dashboard;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Position of a <see cref="BudgetNode"/> in the <see cref="SankeyChart"/>.
    /// </summary>
    /// <param name="Node">The displayed node.</param>
    /// <param name="X">Left side of the bar.</param>
    /// <param name="Y">Top of the bar.</param>
    /// <param name="Width">Available width for the bar and its label.</param>
    /// <param name="Height">Height of the bar.</param>
    /// <param name="Opacity">Opacity while the node appears.</param>
    public sealed record SankeyNodeLayout(BudgetNode Node, double X, double Y, double Width, double Height, double Opacity = 1)
    {
        /// <summary>
        /// Gets the vertical center of the bar and its label.
        /// </summary>
        public double CenterY => Y + Height / 2;
    }
}
