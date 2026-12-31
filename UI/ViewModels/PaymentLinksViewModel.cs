using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Models;
using System.Collections.ObjectModel;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the links to payments that are not displayed as variable expenses.
    /// </summary>
    public sealed partial class PaymentLinksViewModel : ObservableObject
    {
        private readonly Func<Guid, Task> _deleteLink;

        /// <param name="links">The links.</param>
        /// <param name="beneficiaries">Names of the beneficiaries by their id.</param>
        /// <param name="deleteLink">Deletes the link with an id from the database.</param>
        public PaymentLinksViewModel(
            IEnumerable<PaymentLink> links, IReadOnlyDictionary<Guid, string> beneficiaries, Func<Guid, Task> deleteLink)
        {
            _deleteLink = deleteLink;

            foreach (PaymentLink link in links)
            {
                string? beneficiary = link.BeneficiaryId is Guid id ? beneficiaries.GetValueOrDefault(id) : null;
                Items.Add(new PaymentLinkViewModel(link, beneficiary, this));
            }
        }

        public ObservableCollection<PaymentLinkViewModel> Items { get; } = [];

        public bool HasItems => Items.Count > 0;

        public async Task DeleteAsync(PaymentLinkViewModel link)
        {
            Items.Remove(link);
            OnPropertyChanged(nameof(HasItems));
            await _deleteLink(link.Id);
        }
    }
}
