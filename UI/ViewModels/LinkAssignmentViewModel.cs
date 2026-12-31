using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model for linking the payments of a beneficiary or with a similar description
    /// to a static expense or a saving.
    /// </summary>
    public sealed partial class LinkAssignmentViewModel : ObservableObject
    {
        private readonly IReadOnlyList<RecurringItem> _targets;

        /// <param name="type">What the payments are linked to.</param>
        /// <param name="targets">The static expenses or savings to choose from.</param>
        /// <param name="selectedId">Id of the initially selected target, or <see langword="null"/> for none.</param>
        /// <param name="beneficiary">Name of the beneficiary, or <see langword="null"/> if it is not known.</param>
        /// <param name="filter">Defines which descriptions are linked if the beneficiary is not used.</param>
        public LinkAssignmentViewModel(
            LinkTargetType type,
            IReadOnlyList<RecurringItem> targets,
            Guid? selectedId,
            string? beneficiary,
            DescriptionFilterViewModel filter)
        {
            _targets = targets;

            Title = ResourceManager.GetString($"LinkAssignmentDialog/{type}Title");
            TargetHeader = ResourceManager.GetString($"LinkAssignmentDialog/{type}Header");
            TargetPlaceholder = ResourceManager.GetString($"LinkAssignmentDialog/{type}Placeholder");
            NoTargetsText = ResourceManager.GetString($"LinkAssignmentDialog/{type}Missing");

            int sign = type == LinkTargetType.Saving ? 1 : -1;
            Targets = targets
                .Select(target => $"{target.Name} ({AmountFormatter.Format(sign * target.Amount)})")
                .ToList();
            TargetIndex = targets.ToList().FindIndex(target => target.Id == selectedId);
            HasBeneficiary = beneficiary is not null;
            BeneficiaryText = string.Format(ResourceManager.GetString("LinkAssignmentDialog/BeneficiaryScope"), beneficiary);
            IsForBeneficiary = HasBeneficiary;
            Filter = filter;
            Filter.PropertyChanged += (_, _) => OnPropertyChanged(nameof(CanSave));
        }

        public string Title { get; }

        public string TargetHeader { get; }

        public string TargetPlaceholder { get; }

        /// <summary>
        /// Gets the static expenses or savings to choose from.
        /// </summary>
        public IReadOnlyList<string> Targets { get; }

        public bool HasNoTargets => Targets.Count == 0;

        /// <summary>
        /// Gets the text that is displayed if there are no <see cref="Targets"/>.
        /// </summary>
        public string NoTargetsText { get; }

        /// <summary>
        /// Gets or sets the selected entry of <see cref="Targets"/>. This is -1 if nothing is selected.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        public partial int TargetIndex { get; set; }

        public Guid? TargetId => _targets.ElementAtOrDefault(TargetIndex)?.Id;

        public bool HasBeneficiary { get; }

        /// <summary>
        /// Gets the text of the option that links all payments of the beneficiary.
        /// </summary>
        public string BeneficiaryText { get; }

        /// <summary>
        /// Gets or sets whether all payments of the beneficiary are linked, regardless of their description.
        /// </summary>
        [ObservableProperty]
        [NotifyPropertyChangedFor(nameof(IsForDescription))]
        [NotifyPropertyChangedFor(nameof(CanSave))]
        public partial bool IsForBeneficiary { get; set; }

        public bool IsForDescription => !IsForBeneficiary;

        public DescriptionFilterViewModel Filter { get; }

        public bool CanSave => TargetId is not null && (IsForBeneficiary || Filter.IsValid);
    }
}
