namespace PersFinanceManager.Models
{
    /// <summary>
    /// Defines how the description of an expense is compared. The first types are more specific, so they take precedence.
    /// </summary>
    public enum DescriptionMatchType
    {
        /// <summary>The complete description has to be the same.</summary>
        Exact,

        /// <summary>The description has to contain all of the texts.</summary>
        ContainsAll,

        /// <summary>The description has to contain at least one of the texts.</summary>
        ContainsAny,

        /// <summary>The description has to match a regular expression.</summary>
        Regex
    }
}
