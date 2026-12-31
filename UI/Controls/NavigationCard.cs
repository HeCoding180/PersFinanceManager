using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation.Peers;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Clickable card that opens another page. Unlike a clickable <see cref="SettingsCard"/>, it can also be opened by
    /// screen readers.
    /// </summary>
    public sealed partial class NavigationCard : SettingsCard
    {
        public NavigationCard()
        {
            IsClickEnabled = true;
            Click += (_, _) => Open();
        }

        /// <summary>
        /// Occurs when the card is clicked or opened by a screen reader.
        /// </summary>
        public event RoutedEventHandler? Opened;

        internal void Open() => Opened?.Invoke(this, new RoutedEventArgs());

        protected override AutomationPeer OnCreateAutomationPeer() => new NavigationCardAutomationPeer(this);
    }
}
