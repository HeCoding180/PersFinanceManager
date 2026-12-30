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
        /// Shows the dialog again after it was hidden by <see cref="SuspendAsync"/>, and waits until it is open.
        /// </summary>
        /// <remarks>
        /// Changing a list that is displayed in the dialog can crash the app while the dialog is still opening.
        /// </remarks>
        public async Task ResumeAsync()
        {
            if (_resumed is not TaskCompletionSource resumed)
                return;

            // Don't continue within the event, as the dialog is still being opened there.
            TaskCompletionSource opened = new(TaskCreationOptions.RunContinuationsAsynchronously);

            _hidden = null;
            _resumed = null;

            dialog.Opened += Dialog_Opened;
            dialog.Closed += Dialog_Closed;

            try
            {
                resumed.SetResult();
                await opened.Task;
            }
            finally
            {
                dialog.Opened -= Dialog_Opened;
                dialog.Closed -= Dialog_Closed;
            }

            void Dialog_Opened(ContentDialog sender, ContentDialogOpenedEventArgs args) => opened.TrySetResult();

            void Dialog_Closed(ContentDialog sender, ContentDialogClosedEventArgs args) => opened.TrySetResult();
        }
    }
}
