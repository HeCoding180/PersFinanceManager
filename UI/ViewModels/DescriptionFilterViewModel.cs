using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for editing which descriptions a <see cref="DescriptionFilter"/> applies to.
    /// </summary>
    public sealed partial class DescriptionFilterViewModel : ObservableObject
    {
        private readonly Func<DescriptionMatchType, string, int> _countMatches;

        /// <param name="matchType">The initial type.</param>
        /// <param name="pattern">The initial pattern.</param>
        /// <param name="countMatches">Gets the number of expenses the filter would be used for.</param>
        public DescriptionFilterViewModel(
            DescriptionMatchType matchType, string pattern, Func<DescriptionMatchType, string, int> countMatches)
        {
            _countMatches = countMatches;

            // The matches are updated by both, which already need the pattern.
            Pattern = pattern;
            MatchTypeIndex = (int)matchType;
        }

        //   ---   Properties   ---

        /// <summary>
        /// Gets or sets the selected <see cref="DescriptionMatchType"/>.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(HasSeveralTexts))]
        [NotifyPropertyChangedFor(nameof(IsValid))]
        public partial int MatchTypeIndex { get; set; }

        public DescriptionMatchType MatchType => (DescriptionMatchType)MatchTypeIndex;

        /// <summary>
        /// Gets whether several texts can be entered.
        /// </summary>
        public bool HasSeveralTexts => MatchType is DescriptionMatchType.ContainsAll or DescriptionMatchType.ContainsAny;

        /// <summary>
        /// Gets or sets what the description is compared with (see <see cref="DescriptionFilter.Pattern"/>).
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsValid))]
        public partial string Pattern { get; set; }

        public string TrimmedPattern => Pattern.Trim();

        public bool IsValid => DescriptionFilter.IsValid(MatchType, Pattern);

        /// <summary>
        /// Gets a text with the number of expenses the filter applies to, or why it can't be used.
        /// </summary>
        [ObservableProperty]
        public partial string Matches { get; private set; } = "";

        //   ---   Private Methods   ---

        private void UpdateMatches()
            => Matches = IsValid || TrimmedPattern.Length == 0
                ? string.Format(
                    ResourceManager.GetString("DescriptionFilterEditor/Matches"), _countMatches(MatchType, TrimmedPattern))
                : ResourceManager.GetString("DescriptionFilterEditor/InvalidRegex");

        partial void OnMatchTypeIndexChanged(int value) => UpdateMatches();

        partial void OnPatternChanged(string value) => UpdateMatches();
    }
}
