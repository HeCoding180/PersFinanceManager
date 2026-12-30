using global::Windows.Globalization.NumberFormatting;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Lets the user edit the amount and time period of a recurring income or expense.
    /// </summary>
    public sealed partial class RecurringAmountEditor : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(RecurringItemViewModel), typeof(RecurringAmountEditor), new PropertyMetadata(null));

        public RecurringAmountEditor()
        {
            InitializeComponent();

            AmountBox.Maximum = RecurringItemViewModel.MAXIMUM_AMOUNT;
            PeriodCountBox.Maximum = RecurringItemViewModel.MAXIMUM_PERIOD_COUNT;

            // Only whole numbers of time units are supported.
            PeriodCountBox.NumberFormatter = new DecimalFormatter
            {
                FractionDigits = 0,
                NumberRounder = new IncrementNumberRounder
                {
                    Increment = 1,
                    RoundingAlgorithm = RoundingAlgorithm.RoundHalfAwayFromZero
                }
            };
        }

        public RecurringItemViewModel? ViewModel
        {
            get => (RecurringItemViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }
    }
}
