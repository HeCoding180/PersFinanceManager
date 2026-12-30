using Microsoft.UI.Xaml.Controls;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// A dialog that is open, but may be hidden while another one is displayed on top of it.
    /// </summary>
    internal sealed class OpenDialog(ContentDialog dialog)
    {
        private TaskCompletionSource? _hidden;
        private TaskCompletionSource? _resumed;

        /// <summary>
        /// Shows the dialog until the user closes it.
        /// </summary>
        public async Task<ContentDialogResult> ShowAsync()
        {
            while (true)
            {
                ContentDialogResult result = await dialog.ShowAsync();

                if (_hidden is null || _resumed is null)
                    return result;

                Task resumed = _resumed.Task;
                _hidden.SetResult();
                await resumed;
            }
        }

        /// <summary>
        /// Hides the dialog without closing it.
        /// </summary>
        public Task SuspendAsync()
        {
            _hidden = new TaskCompletionSource();
            _resumed = new TaskCompletionSource();

            dialog.Hide();
            return _hidden.Task;
        }

        /// <summary>
        /// Shows the dialog again after it was hidden by <see cref="SuspendAsync"/>.
        /// </summary>
        public void Resume()
        {
            TaskCompletionSource? resumed = _resumed;

            _hidden = null;
            _resumed = null;
            resumed?.SetResult();
        }
    }
}
