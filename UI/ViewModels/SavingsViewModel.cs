using PersFinanceManager.Database;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Dialogs;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the savings page.
    /// </summary>
    public sealed partial class SavingsViewModel(IDialogService dialogs) : RecurringItemsViewModel
    {
        private Budget _budget = new();

        /// <remarks>
        /// The balance of a saving increases.
        /// </remarks>
        protected override int BalanceSign => 1;

        //   ---   Public Methods   ---

        /// <summary>
        /// Gets how much money per year is not used for anything else than a saving.
        /// </summary>
        /// <param name="saving">A new or existing saving. Its own amount is not subtracted.</param>
        public decimal GetYearlyLeftover(SavingViewModel saving)
        {
            // The savings could have been changed after the budget was loaded.
            decimal otherSavings = Items.Where(item => item != saving).Sum(item => item.ToModel().GetYearlyBalance());
            return (_budget with { Savings = otherSavings }).Leftover;
        }

        //   ---   Protected Methods   ---

        protected override async Task<IReadOnlyList<RecurringItemViewModel>> LoadItemsAsync()
        {
            Budget budget = await BudgetStore.LoadAsync(DateOnly.FromDateTime(DateTime.Today));
            List<Saving> savings = await SavingStore.LoadAsync();

            ILookup<Guid, SavingLink> links = (await PaymentLinkStore.LoadAsync<SavingLink>()).ToLookup(link => link.SavingId);
            Dictionary<Guid, string> beneficiaries = (await VariableExpenseStore.LoadBeneficiariesAsync())
                .ToDictionary(beneficiary => beneficiary.Id, beneficiary => beneficiary.Name);

            _budget = budget;
            return savings.ConvertAll(
                saving => new SavingViewModel(saving, CreateLinks(links[saving.Id], beneficiaries), this, dialogs));
        }

        protected override Task SaveItemsAsync(params RecurringItemViewModel[] items)
            => SavingStore.SaveAsync([.. items.Cast<SavingViewModel>().Select(item => item.ToModel())]);

        protected override async Task DeleteItemAsync(Guid id)
        {
            await SavingStore.DeleteAsync(id);
            await UpdateBudgetAsync();
        }

        protected override async Task<RecurringItemViewModel?> CreateItemAsync(int colorIndex, int sortOrder)
        {
            SavingViewModel saving = new(
                new Saving { ColorIndex = colorIndex, SortOrder = sortOrder }, CreateLinks([], []), this, dialogs);

            return await dialogs.EditNewSavingAsync(saving) ? saving : null;
        }

        protected override void OnTotalsUpdated()
        {
            foreach (SavingViewModel saving in Items.Cast<SavingViewModel>())
                saving.UpdateLeftover();
        }

        //   ---   Private Methods   ---

        private PaymentLinksViewModel CreateLinks(IEnumerable<SavingLink> links, Dictionary<Guid, string> beneficiaries)
            => new(
                links,
                beneficiaries,
                id => RunDatabaseOperationAsync(async () =>
                {
                    await PaymentLinkStore.DeleteAsync<SavingLink>(id);
                    await UpdateBudgetAsync();
                }));

        /// <summary>
        /// Has to be called when payments are not linked anymore, as they count as variable expenses again.
        /// </summary>
        private async Task UpdateBudgetAsync()
        {
            int loadAttempt = LoadAttempt;
            Budget budget = await BudgetStore.LoadAsync(DateOnly.FromDateTime(DateTime.Today));

            // The page could have been closed in the meantime.
            if (loadAttempt != LoadAttempt)
                return;

            _budget = budget;
            OnTotalsUpdated();
        }
    }
}
