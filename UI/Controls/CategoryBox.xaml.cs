using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.UI.ViewModels;
using System.Collections.Specialized;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Lets the user select an expense category.
    /// </summary>
    /// <remarks>
    /// The list displays a copy of the categories, which is only updated while the control is loaded. Otherwise, the boxes
    /// of closed dialogs would still react to a new category, which can crash the app.
    /// </remarks>
    public sealed partial class CategoryBox : UserControl
    {
        public static readonly DependencyProperty OptionsProperty = DependencyProperty.Register(
            nameof(Options), typeof(ExpenseCategoryOptions), typeof(CategoryBox),
            new PropertyMetadata(null, (sender, _) => ((CategoryBox)sender).OnOptionsChanged()));

        public static readonly DependencyProperty SelectedIndexProperty = DependencyProperty.Register(
            nameof(SelectedIndex), typeof(int), typeof(CategoryBox),
            new PropertyMetadata(0, (sender, _) => ((CategoryBox)sender).UpdateSelection()));

        private ExpenseCategoryOptions? _observedOptions;
        private bool _isUpdating;

        public CategoryBox()
        {
            InitializeComponent();

            Loaded += (_, _) => Observe(Options);
            Unloaded += CategoryBox_Unloaded;
        }

        /// <summary>
        /// Gets or sets the categories to choose from.
        /// </summary>
        public ExpenseCategoryOptions? Options
        {
            get => (ExpenseCategoryOptions?)GetValue(OptionsProperty);
            set => SetValue(OptionsProperty, value);
        }

        /// <summary>
        /// Gets or sets the index of the selected category in <see cref="Options"/>.
        /// </summary>
        public int SelectedIndex
        {
            get => (int)GetValue(SelectedIndexProperty);
            set => SetValue(SelectedIndexProperty, value);
        }

        private void OnOptionsChanged()
        {
            if (IsLoaded)
                Observe(Options);
        }

        private void Observe(ExpenseCategoryOptions? options)
        {
            if (_observedOptions is not null)
                _observedOptions.Items.CollectionChanged -= Items_CollectionChanged;

            _observedOptions = options;

            if (_observedOptions is null)
                return;

            _observedOptions.Items.CollectionChanged += Items_CollectionChanged;
            UpdateItems();
        }

        private void UpdateItems()
        {
            // Replacing the items clears the selection, which must not be applied to the property.
            _isUpdating = true;
            OptionsBox.ItemsSource = _observedOptions?.Items.ToList();
            _isUpdating = false;

            UpdateSelection();
        }

        private void UpdateSelection()
        {
            // The items are missing until the control is loaded.
            if (SelectedIndex < OptionsBox.Items.Count)
                OptionsBox.SelectedIndex = SelectedIndex;
        }

        private void CategoryBox_Unloaded(object sender, RoutedEventArgs e)
        {
            // The event is raised late, so the control could already be loaded again.
            if (!IsLoaded)
                Observe(null);
        }

        private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e) => UpdateItems();

        private void OptionsBox_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (!_isUpdating && OptionsBox.SelectedIndex >= 0)
                SelectedIndex = OptionsBox.SelectedIndex;
        }
    }
}
