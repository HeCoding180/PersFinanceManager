using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Configuration;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// View model of the general settings page.
    /// </summary>
    public sealed partial class GeneralSettingsViewModel : ObservableObject
    {
        public GeneralSettingsViewModel()
        {
            CurrencyIndex = (int)ConfigManager.Config.Currency;
        }

        /// <summary>
        /// Gets or sets the selected <see cref="Currency"/>. Changes are saved immediately.
        /// </summary>
        [ObservableProperty]
        public partial int CurrencyIndex { get; set; }

        partial void OnCurrencyIndexChanged(int value) => ConfigManager.Config.Currency = (Currency)value;
    }
}
