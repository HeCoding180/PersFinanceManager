using CommunityToolkit.Mvvm.Input;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of a link in a <see cref="PaymentLinksViewModel"/>.
    /// </summary>
    /// <param name="link">The link.</param>
    /// <param name="beneficiary">Name of the linked beneficiary, or <see langword="null"/> if descriptions are linked.</param>
    /// <param name="owner">The list of links.</param>
    public sealed partial class PaymentLinkViewModel(PaymentLink link, string? beneficiary, PaymentLinksViewModel owner)
    {
        public Guid Id { get; } = link.Id;

        /// <summary>
        /// Gets a text that describes which payments are linked.
        /// </summary>
        public string Text { get; } = beneficiary is null
            ? DescriptionFilterFormatter.Format(link)
            : string.Format(ResourceManager.GetString("PaymentLinksView/LinkedBeneficiary"), beneficiary);

        [RelayCommand]
        private Task DeleteAsync() => owner.DeleteAsync(this);
    }
}
