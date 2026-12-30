using System.Text.RegularExpressions;

namespace PersFinanceManager.Models
{
    /// <summary>
    /// Base class for everything that applies to expenses with a certain description. Upper and lower case are treated as equal.
    /// </summary>
    public abstract class DescriptionFilter
    {
        private Regex? _regex;

        public Guid Id { get; init; } = Guid.NewGuid();

        public DescriptionMatchType MatchType { get; init; }

        /// <summary>
        /// Gets the text, the regular expression or the texts to search for, which are on separate lines.
        /// </summary>
        public string Pattern { get; init; } = "";

        /// <summary>
        /// Checks whether a filter can be used, so it is neither empty nor an invalid regular expression.
        /// </summary>
        public static bool IsValid(DescriptionMatchType matchType, string pattern)
        {
            if (string.IsNullOrWhiteSpace(pattern))
                return false;

            return matchType != DescriptionMatchType.Regex || TryCreateRegex(pattern) is not null;
        }

        /// <summary>
        /// Sorts filters, starting with the one that takes precedence if several of them match.
        /// </summary>
        public static IEnumerable<T> OrderByPrecedence<T>(IEnumerable<T> filters) where T : DescriptionFilter
            => filters
                .OrderBy(filter => filter.MatchType)
                .ThenByDescending(filter => filter.Pattern.Length)
                .ThenBy(filter => filter.Id);

        /// <summary>
        /// Checks whether the filter applies to a description. Nothing matches if one of them is empty.
        /// </summary>
        public bool IsMatch(string description)
        {
            if (description.Length == 0 || string.IsNullOrWhiteSpace(Pattern))
                return false;

            return MatchType switch
            {
                DescriptionMatchType.Exact => description.Equals(Pattern.Trim(), StringComparison.OrdinalIgnoreCase),
                DescriptionMatchType.ContainsAll => GetTexts() is { Length: > 0 } texts && texts.All(IsContained),
                DescriptionMatchType.ContainsAny => GetTexts().Any(IsContained),
                DescriptionMatchType.Regex => (_regex ??= TryCreateRegex(Pattern))?.IsMatch(description) ?? false,
                _ => false
            };

            bool IsContained(string text) => description.Contains(text, StringComparison.OrdinalIgnoreCase);
        }

        /// <remarks>
        /// Without backtracking, the user can't enter an expression that takes extremely long.
        /// </remarks>
        private static Regex? TryCreateRegex(string pattern)
        {
            try
            {
                return new Regex(
                    pattern.Trim(), RegexOptions.IgnoreCase | RegexOptions.CultureInvariant | RegexOptions.NonBacktracking);
            }
            catch (Exception ex) when (ex is ArgumentException or NotSupportedException)
            {
                return null;
            }
        }

        private string[] GetTexts()
            => Pattern.Split(['\r', '\n'], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
    }
}
