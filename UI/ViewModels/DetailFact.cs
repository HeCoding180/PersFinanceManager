namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// A single value in the details of the dashboard.
    /// </summary>
    /// <param name="Label">Describes the value.</param>
    /// <param name="Value">The displayed value.</param>
    public sealed record DetailFact(string Label, string Value);
}
