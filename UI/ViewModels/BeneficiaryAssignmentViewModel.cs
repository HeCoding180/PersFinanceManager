using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for assigning a beneficiary to all expenses with a similar description.
    /// </summary>
    public sealed partial class BeneficiaryAssignmentViewModel : ObservableObject
    {
        private readonly IReadOnlyList<string> _names;
        private readonly Func<BeneficiaryRule, int> _countMatches;

        /// <param name="name">Name of the current beneficiary. Empty if it is not known.</param>
        /// <param name="description">The description of the expense.</param>
        /// <param name="names">Names of the existing beneficiaries.</param>
        /// <param name="countMatches">Gets the number of expenses a rule would be used for.</param>
        public BeneficiaryAssignmentViewModel(
            string name, string description, IReadOnlyList<string> names, Func<BeneficiaryRule, int> countMatches)
        {
            _names = names;
            _countMatches = countMatches;

            Name = name;
            Pattern = description;
            UpdateMatches();
        }

        //   ---   Properties   ---

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        public partial string Name { get; set; }

        public string TrimmedName => Name.Trim();

        /// <summary>
        /// Gets the existing beneficiaries that contain the entered name.
        /// </summary>
        [ObservableProperty]
        public partial IReadOnlyList<string> Suggestions { get; private set; } = [];

        /// <summary>
        /// Gets or sets the selected <see cref="DescriptionMatchType"/>.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        [NotifyPropertyChangedFor(nameof(HasSeveralTexts))]
        public partial int MatchTypeIndex { get; set; }

        /// <summary>
        /// Gets whether several texts can be entered.
        /// </summary>
        public bool HasSeveralTexts
            => (DescriptionMatchType)MatchTypeIndex is DescriptionMatchType.ContainsAll or DescriptionMatchType.ContainsAny;

        /// <summary>
        /// Gets or sets what the description is compared with (see <see cref="DescriptionFilter.Pattern"/>).
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        public partial string Pattern { get; set; }

        /// <summary>
        /// Gets a text with the number of expenses the beneficiary will be assigned to.
        /// </summary>
        [ObservableProperty]
        public partial string Matches { get; private set; } = "";

        public bool CanSave
            => TrimmedName.Length > 0 && DescriptionFilter.IsValid((DescriptionMatchType)MatchTypeIndex, Pattern);

        //   ---   Public Methods   ---

        public BeneficiaryRule CreateRule(Guid beneficiaryId)
            => new()
            {
                BeneficiaryId = beneficiaryId,
                MatchType = (DescriptionMatchType)MatchTypeIndex,
                Pattern = Pattern.Trim()
            };

        //   ---   Private Methods   ---

        private void UpdateMatches()
            => Matches = Pattern.Trim().Length == 0 || DescriptionFilter.IsValid((DescriptionMatchType)MatchTypeIndex, Pattern)
                ? string.Format(
                    ResourceManager.GetString("BeneficiaryAssignmentDialog/Matches"), _countMatches(CreateRule(Guid.Empty)))
                : ResourceManager.GetString("BeneficiaryAssignmentDialog/InvalidRegex");

        partial void OnNameChanged(string value)
            => Suggestions = _names.Where(name => name.Contains(TrimmedName, StringComparison.CurrentCultureIgnoreCase)).ToList();

        partial void OnMatchTypeIndexChanged(int value) => UpdateMatches();

        partial void OnPatternChanged(string value) => UpdateMatches();
    }
}
