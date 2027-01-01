using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using PersFinanceManager.UI.ViewModels;
using Windows.Foundation;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Displays the average of the variable expenses, followed by a table for every month.
    /// </summary>
    public sealed partial class VariableExpensesView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(VariableExpensesViewModel), typeof(VariableExpensesView),
            new PropertyMetadata(null, (sender, _) => ((VariableExpensesView)sender).UpdateSource()));

        private const int MAX_RESTORE_PASSES = 3;

        private VariableExpensesViewModel? _observed;
        private ScrollViewer? _scrollViewer;

        /// <summary>
        /// Position of the month header before its filter changes, or <see langword="null"/> if it is not visible.
        /// </summary>
        private double? _headerPosition;

        public VariableExpensesView()
        {
            InitializeComponent();

            Loaded += (_, _) => Observe(ViewModel);
            Unloaded += (_, _) => Observe(null);
        }

        public VariableExpensesViewModel? ViewModel
        {
            get => (VariableExpensesViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        private void UpdateSource()
        {
            MonthsSource.Source = ViewModel?.Months;

            if (IsLoaded)
                Observe(ViewModel);
        }

        /// <summary>
        /// Only observes the view model while the view is displayed, as it would be kept in memory otherwise.
        /// </summary>
        private void Observe(VariableExpensesViewModel? viewModel)
        {
            if (_observed is not null)
            {
                _observed.FilterChanging -= ViewModel_FilterChanging;
                _observed.FilterChanged -= ViewModel_FilterChanged;
            }

            _observed = viewModel;

            if (_observed is not null)
            {
                _observed.FilterChanging += ViewModel_FilterChanging;
                _observed.FilterChanged += ViewModel_FilterChanged;
            }
        }

        private void ViewModel_FilterChanging(object? sender, VariableExpenseMonthViewModel month)
        {
            _scrollViewer ??= FindScrollViewer(ExpensesList);
            _headerPosition = _scrollViewer is not null && FindHeader(month) is UIElement header
                ? GetPosition(header, _scrollViewer)
                : null;
        }

        private void ViewModel_FilterChanged(object? sender, VariableExpenseMonthViewModel month)
        {
            if (_scrollViewer is not null && _headerPosition is double position)
                RestorePosition(month, _scrollViewer, position);
        }

        /// <summary>
        /// Scrolls the header of a month back to where it was. The list can keep the next month in place instead
        /// when the rows of a month change.
        /// </summary>
        private void RestorePosition(VariableExpenseMonthViewModel month, ScrollViewer scrollViewer, double position)
        {
            // The list only uses the new height of the header once its panel is measured again, and can move the header then.
            for (int i = 0; i < MAX_RESTORE_PASSES; i++)
            {
                ExpensesList.ItemsPanelRoot?.InvalidateMeasure();
                ExpensesList.UpdateLayout();

                if (FindHeader(month) is null)
                {
                    ExpensesList.ScrollIntoView(month[0], ScrollIntoViewAlignment.Leading);
                    ExpensesList.UpdateLayout();
                }

                if (FindHeader(month) is not UIElement header)
                    return;

                double distance = GetPosition(header, scrollViewer) - position;

                if (Math.Abs(distance) >= 1)
                    scrollViewer.ChangeView(null, scrollViewer.VerticalOffset + distance, null, disableAnimation: true);
                else if (i > 0)
                    return;
            }
        }

        /// <summary>
        /// Gets the container of the header, or <see langword="null"/> if it is too far away to be created.
        /// </summary>
        private DependencyObject? FindHeader(VariableExpenseMonthViewModel month)
            => month.Count > 0 && ExpensesList.ContainerFromItem(month[0]) is DependencyObject row
                ? ExpensesList.GroupHeaderContainerFromItemContainer(row)
                : null;

        private static double GetPosition(UIElement element, UIElement relativeTo)
            => element.TransformToVisual(relativeTo).TransformPoint(new Point()).Y;

        private static ScrollViewer? FindScrollViewer(DependencyObject parent)
        {
            for (int i = 0; i < VisualTreeHelper.GetChildrenCount(parent); i++)
            {
                DependencyObject child = VisualTreeHelper.GetChild(parent, i);

                if ((child as ScrollViewer ?? FindScrollViewer(child)) is ScrollViewer scrollViewer)
                    return scrollViewer;
            }

            return null;
        }
    }
}
