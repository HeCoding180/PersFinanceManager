using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Details of the selected part of the dashboard.
    /// </summary>
    public sealed partial class BudgetNodeDetailsView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(BudgetNodeDetailsViewModel), typeof(BudgetNodeDetailsView),
            new PropertyMetadata(null, (sender, _) => ((BudgetNodeDetailsView)sender).UpdateColor()));

        public BudgetNodeDetailsView()
        {
            InitializeComponent();
            ActualThemeChanged += (_, _) => UpdateColor();
        }

        /// <summary>
        /// Gets or sets the displayed details, or <see langword="null"/> if nothing is selected.
        /// </summary>
        public BudgetNodeDetailsViewModel? ViewModel
        {
            get => (BudgetNodeDetailsViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        private void UpdateColor()
        {
            if (ViewModel is not null)
                TargetBar.Foreground = ItemColors.CreateBrush(ViewModel.Node.ColorIndex, ActualTheme);
        }
    }
}
