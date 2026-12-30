using PersFinanceManager.Models;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.Formatting
{
    /// <summary>
    /// Describes which expenses a <see cref="DescriptionFilter"/> applies to.
    /// </summary>
    internal static class DescriptionFilterFormatter
    {
        public static string Format(DescriptionFilter filter)
            => string.Format(
                ResourceManager.GetString($"DescriptionFilters/{filter.MatchType}"),
                string.Join(", ", filter.Pattern.Split(
                    ['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)));
    }
}
