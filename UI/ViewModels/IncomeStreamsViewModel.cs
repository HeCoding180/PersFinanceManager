using PersFinanceManager.Database;
using PersFinanceManager.Models;
using PersFinanceManager.UI.Dialogs;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the income streams page.
    /// </summary>
    public sealed partial class IncomeStreamsViewModel(IDialogService dialogs) : RecurringItemsViewModel
    {
        protected override int BalanceSign => 1;

        protected override async Task<IReadOnlyList<RecurringItemViewModel>> LoadItemsAsync()
        {
            List<IncomeStream> streams = await IncomeStreamStore.LoadAsync();
            return streams.ConvertAll(stream => new IncomeStreamViewModel(stream, this, dialogs));
        }

        protected override Task SaveItemsAsync(params RecurringItemViewModel[] items)
            => IncomeStreamStore.SaveAsync([.. items.Cast<IncomeStreamViewModel>().Select(item => item.ToModel())]);

        protected override Task DeleteItemAsync(Guid id) => IncomeStreamStore.DeleteAsync(id);

        protected override async Task<RecurringItemViewModel?> CreateItemAsync(int colorIndex, int sortOrder)
        {
            IncomeStreamViewModel stream = new(
                new IncomeStream { ColorIndex = colorIndex, SortOrder = sortOrder }, this, dialogs);

            return await dialogs.EditNewIncomeStreamAsync(stream) ? stream : null;
        }
    }
}
