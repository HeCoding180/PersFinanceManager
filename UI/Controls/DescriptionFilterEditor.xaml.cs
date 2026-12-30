using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Lets the user edit which descriptions a filter applies to.
    /// </summary>
    public sealed partial class DescriptionFilterEditor : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(DescriptionFilterViewModel), typeof(DescriptionFilterEditor), new PropertyMetadata(null));

        public DescriptionFilterEditor()
        {
            InitializeComponent();
        }

        public DescriptionFilterViewModel? ViewModel
        {
            get => (DescriptionFilterViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }
    }
}
