using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Lets the user edit everything except the name of a saving.
    /// </summary>
    public sealed partial class SavingEditor : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(SavingViewModel), typeof(SavingEditor), new PropertyMetadata(null));

        public SavingEditor()
        {
            InitializeComponent();

            TargetAmountBox.Maximum = RecurringItemViewModel.MAXIMUM_AMOUNT;
            SavedAmountBox.Maximum = RecurringItemViewModel.MAXIMUM_AMOUNT;
        }

        public SavingViewModel? ViewModel
        {
            get => (SavingViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }
    }
}
