using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Row displaying a deduction. The options button only appears while it is needed.
    /// </summary>
    public sealed partial class DeductionView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(DeductionViewModel), typeof(DeductionView), new PropertyMetadata(null));

        private bool _isPointerOver;
        private bool _isFlyoutOpen;

        public DeductionView()
        {
            InitializeComponent();
        }

        public DeductionViewModel? ViewModel
        {
            get => (DeductionViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        private void Row_PointerEntered(object sender, PointerRoutedEventArgs e)
        {
            _isPointerOver = true;
            UpdateOptionsButton();
        }

        private void Row_PointerExited(object sender, PointerRoutedEventArgs e)
        {
            _isPointerOver = false;
            UpdateOptionsButton();
        }

        private void OptionsFlyout_Opened(object? sender, object e)
        {
            _isFlyoutOpen = true;
            UpdateOptionsButton();
        }

        private void OptionsFlyout_Closed(object? sender, object e)
        {
            _isFlyoutOpen = false;
            UpdateOptionsButton();
        }

        private void OptionsButton_FocusChanged(object sender, RoutedEventArgs e) => UpdateOptionsButton();

        /// <remarks>
        /// Changes the opacity instead of the visibility, so the button can still be reached using the keyboard.
        /// </remarks>
        private void UpdateOptionsButton()
            => OptionsButton.Opacity =
                _isPointerOver || _isFlyoutOpen || OptionsButton.FocusState == FocusState.Keyboard ? 1 : 0;
    }
}
