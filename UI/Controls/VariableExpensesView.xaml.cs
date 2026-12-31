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

        public VariableExpensesView()
        {
            InitializeComponent();
        }

        public VariableExpensesViewModel? ViewModel
        {
            get => (VariableExpensesViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        private void UpdateSource() => MonthsSource.Source = ViewModel?.Months;

        private void MonthHeader_FilterToggled(object? sender, Guid id)
        {
            if (sender is not VariableExpenseMonthHeader { ViewModel: VariableExpenseMonthViewModel month })
                return;

            if (FindScrollViewer(ExpensesList) is not ScrollViewer scrollViewer || FindHeader(month) is not UIElement header)
            {
                month.ToggleFilter(id);
                return;
            }

            double position = GetPosition(header, scrollViewer);
            month.ToggleFilter(id);
            RestorePosition(month, scrollViewer, position);
        }

        /// <summary>
        /// Scrolls the header of a month back to where it was. The list can keep the next month in place instead
        /// when the rows of a month change.
        /// </summary>
        private void RestorePosition(VariableExpenseMonthViewModel month, ScrollViewer scrollViewer, double position)
        {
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
        }

        /// <summary>
        /// Gets the container of the header, or <see langword="null"/> if it is too far away to be created.
        /// </summary>
        private DependencyObject? FindHeader(VariableExpenseMonthViewModel month)
            => ExpensesList.ContainerFromItem(month[0]) is DependencyObject row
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
