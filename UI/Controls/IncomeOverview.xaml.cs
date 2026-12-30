using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Card with the total income and its sources.
    /// The compact version displays the current income stream instead of the total.
    /// </summary>
    public sealed partial class IncomeOverview : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(IncomeStreamsViewModel), typeof(IncomeOverview), new PropertyMetadata(null));

        public IncomeOverview()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Raised with the id of an income stream when the user clicks its section of the bar.
        /// </summary>
        public event EventHandler<Guid>? StreamClicked;

        public IncomeStreamsViewModel? ViewModel
        {
            get => (IncomeStreamsViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        private void IncomeBreakdownBar_SectionClicked(object? sender, Guid id) => StreamClicked?.Invoke(this, id);
    }
}
