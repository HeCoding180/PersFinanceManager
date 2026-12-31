using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Lets the user edit everything except the name of an income stream.
    /// </summary>
    public sealed partial class IncomeStreamEditor : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(IncomeStreamViewModel), typeof(IncomeStreamEditor), new PropertyMetadata(null));

        public IncomeStreamEditor()
        {
            InitializeComponent();

            Loaded += (_, _) => DeductionsList.ItemsSource = ViewModel?.Deductions;
            Unloaded += IncomeStreamEditor_Unloaded;
        }

        public IncomeStreamViewModel? ViewModel
        {
            get => (IncomeStreamViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        private void IncomeStreamEditor_Unloaded(object sender, RoutedEventArgs e)
        {
            // The list of a closed dialog would still react to new deductions otherwise, which can crash the app.
            // The event is raised late, so the control could already be loaded again.
            if (!IsLoaded)
                DeductionsList.ItemsSource = null;
        }
    }
}
