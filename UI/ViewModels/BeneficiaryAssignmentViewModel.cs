using CommunityToolkit.Mvvm.ComponentModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for assigning a beneficiary to a single expense or to all expenses with a similar description.
    /// </summary>
    public sealed partial class BeneficiaryAssignmentViewModel : ObservableObject
    {
        private readonly IReadOnlyList<string> _names;

        /// <param name="name">Name of the current beneficiary. Empty if it is not known.</param>
        /// <param name="names">Names of the existing beneficiaries.</param>
        /// <param name="filter">Defines which descriptions the beneficiary is assigned to.</param>
        /// <param name="hasText">Whether the expense has a text that can be used to find similar ones.</param>
        /// <param name="hasOwnBeneficiary">Whether a beneficiary was already set for the single expense.</param>
        public BeneficiaryAssignmentViewModel(
            string name, IReadOnlyList<string> names, DescriptionFilterViewModel filter, bool hasText, bool hasOwnBeneficiary)
        {
            _names = names;
            HasText = hasText;
            HasOwnBeneficiary = hasOwnBeneficiary;
            IsForSimilar = hasText && !hasOwnBeneficiary;

            Name = name;
            Filter = filter;
            Filter.PropertyChanged += (_, _) => OnPropertyChanged(nameof(CanSave));
        }

        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        public partial string Name { get; set; }

        public string TrimmedName => Name.Trim();

        /// <summary>
        /// Gets the existing beneficiaries that contain the entered name.
        /// </summary>
        [ObservableProperty]
        public partial IReadOnlyList<string> Suggestions { get; private set; } = [];

        public bool HasText { get; }

        public bool HasOwnBeneficiary { get; }

        /// <summary>
        /// Gets or sets whether the beneficiary is assigned to all expenses with a similar description.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsForExpense))]
        [NotifyPropertyChangedFor(nameof(CanRemove))]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        public partial bool IsForSimilar { get; set; }

        /// <summary>
        /// Gets whether the beneficiary is only assigned to the expense.
        /// </summary>
        public bool IsForExpense => !IsForSimilar;

        /// <summary>
        /// Gets whether the name can be left empty to remove the beneficiary of the expense.
        /// </summary>
        public bool CanRemove => IsForExpense && HasOwnBeneficiary;

        public DescriptionFilterViewModel Filter { get; }

        public bool CanSave => IsForSimilar ? TrimmedName.Length > 0 && Filter.IsValid : TrimmedName.Length > 0 || CanRemove;

        partial void OnNameChanged(string value)
            => Suggestions = _names.Where(name => name.Contains(TrimmedName, StringComparison.CurrentCultureIgnoreCase)).ToList();
    }
}
