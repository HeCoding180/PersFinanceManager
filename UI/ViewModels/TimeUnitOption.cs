using CommunityToolkit.Mvvm.ComponentModel;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.ViewModels
{
    /// <summary>
    /// A selectable time unit, displayed in its singular or plural form.
    /// </summary>
    public sealed partial class TimeUnitOption : ObservableObject
    {
        private readonly TimeUnit _unit;

        public TimeUnitOption(TimeUnit unit, int count)
        {
            _unit = unit;
            UpdateText(count);
        }

        [ObservableProperty]
        public partial string Text { get; private set; } = "";

        /// <summary>
        /// Adapts the text to the number of units.
        /// </summary>
        public void UpdateText(int count) => Text = ResourceManager.GetWordString(_unit.ToString(), count);
    }
}
