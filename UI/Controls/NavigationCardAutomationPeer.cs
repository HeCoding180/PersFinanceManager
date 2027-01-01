using CommunityToolkit.WinUI.Controls;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Automation.Provider;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Makes a <see cref="NavigationCard"/> available to screen readers. The base class offers itself as the
    /// <see cref="IInvokeProvider"/> of clickable cards without implementing it, which fails with an invalid cast.
    /// </summary>
    public sealed partial class NavigationCardAutomationPeer(NavigationCard owner)
        : SettingsCardAutomationPeer(owner), IInvokeProvider
    {
        public void Invoke()
        {
            if (!IsEnabled())
                throw new ElementNotEnabledException();

            // The caller must not have to wait for the page to open.
            DispatcherQueue.TryEnqueue(() => ((NavigationCard)Owner).Open());
        }
    }
}
