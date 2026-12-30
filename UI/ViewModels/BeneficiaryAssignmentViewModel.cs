using CommunityToolkit.Mvvm.ComponentModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for assigning a beneficiary to all expenses with a similar description.
    /// </summary>
    public sealed partial class BeneficiaryAssignmentViewModel : ObservableObject
    {
        private readonly IReadOnlyList<string> _names;

        /// <param name="name">Name of the current beneficiary. Empty if it is not known.</param>
        /// <param name="names">Names of the existing beneficiaries.</param>
        /// <param name="filter">Defines which descriptions the beneficiary is assigned to.</param>
        public BeneficiaryAssignmentViewModel(string name, IReadOnlyList<string> names, DescriptionFilterViewModel filter)
        {
            _names = names;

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

        public DescriptionFilterViewModel Filter { get; }

        public bool CanSave => TrimmedName.Length > 0 && Filter.IsValid;

        partial void OnNameChanged(string value)
            => Suggestions = _names.Where(name => name.Contains(TrimmedName, StringComparison.CurrentCultureIgnoreCase)).ToList();
    }
}
