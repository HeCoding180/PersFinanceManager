using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using PersFinanceManager.UI.ViewModels;
using System.ComponentModel;
using global::Windows.UI.ViewManagement;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Card with the total of recurring incomes or expenses and its parts.
    /// The compact version displays the current item instead of the total.
    /// </summary>
    public sealed partial class RecurringOverview : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(RecurringItemsViewModel), typeof(RecurringOverview),
            new PropertyMetadata(null, (sender, e) => ((RecurringOverview)sender).OnViewModelChanged(e)));

        public static readonly DependencyProperty MonthlyHeaderProperty = DependencyProperty.Register(
            nameof(MonthlyHeader), typeof(string), typeof(RecurringOverview), new PropertyMetadata(""));

        public static readonly DependencyProperty YearlyHeaderProperty = DependencyProperty.Register(
            nameof(YearlyHeader), typeof(string), typeof(RecurringOverview), new PropertyMetadata(""));

        public static readonly DependencyProperty ShareFormatProperty = DependencyProperty.Register(
            nameof(ShareFormat), typeof(string), typeof(RecurringOverview), new PropertyMetadata(""));

        private static readonly TimeSpan _transitionDuration = TimeSpan.FromMilliseconds(200);

        /// <summary>
        /// The user can turn off animations in the Windows settings.
        /// </summary>
        private readonly bool _areAnimationsEnabled = new UISettings().AnimationsEnabled;

        private Storyboard? _resizeStoryboard;

        public RecurringOverview()
        {
            InitializeComponent();

            if (_areAnimationsEnabled)
            {
                TotalPanel.OpacityTransition = new ScalarTransition { Duration = _transitionDuration };
                CurrentItemPanel.OpacityTransition = new ScalarTransition { Duration = _transitionDuration };
            }

            TotalPanel.SizeChanged += (_, _) => UpdateHeaderHeight();
            CurrentItemPanel.SizeChanged += (_, _) => UpdateHeaderHeight();
        }

        /// <summary>
        /// Raised with the id of an item when the user clicks its section of the bar.
        /// </summary>
        public event EventHandler<Guid>? ItemClicked;

        public RecurringItemsViewModel? ViewModel
        {
            get => (RecurringItemsViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        /// <summary>
        /// Gets or sets the header of the monthly total.
        /// </summary>
        public string MonthlyHeader
        {
            get => (string)GetValue(MonthlyHeaderProperty);
            set => SetValue(MonthlyHeaderProperty, value);
        }

        /// <summary>
        /// Gets or sets the header of the yearly total.
        /// </summary>
        public string YearlyHeader
        {
            get => (string)GetValue(YearlyHeaderProperty);
            set => SetValue(YearlyHeaderProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that describes the share of an item. <c>{0}</c> is replaced with the percentage.
        /// </summary>
        public string ShareFormat
        {
            get => (string)GetValue(ShareFormatProperty);
            set => SetValue(ShareFormatProperty, value);
        }

        /// <summary>
        /// Gets the height of the expanded version, regardless of which one is displayed.
        /// </summary>
        public double ExpandedHeight => ActualHeight - HeaderHeight + TotalPanel.ActualHeight;

        /// <summary>
        /// Gets the height of the compact version, regardless of which one is displayed.
        /// </summary>
        public double CompactHeight => ActualHeight - HeaderHeight + CurrentItemPanel.ActualHeight;

        /// <summary>
        /// Gets the height the header takes up in the card.
        /// </summary>
        /// <remarks>
        /// The actual height can't be used, as it includes the part of the hidden version that is cut off.
        /// </remarks>
        private double HeaderHeight => HeaderGrid.DesiredSize.Height;

        private void OnViewModelChanged(DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is RecurringItemsViewModel oldViewModel)
                oldViewModel.PropertyChanged -= ViewModel_PropertyChanged;

            if (e.NewValue is RecurringItemsViewModel newViewModel)
                newViewModel.PropertyChanged += ViewModel_PropertyChanged;

            UpdateVersion();
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(RecurringItemsViewModel.IsOverviewCompact))
                UpdateVersion();
        }

        /// <summary>
        /// Fades to the version that should be displayed.
        /// </summary>
        private void UpdateVersion()
        {
            bool isCompact = ViewModel?.IsOverviewCompact ?? false;
            double targetOpacity = isCompact ? 1 : 0;

            // Also called when another item becomes the current one, which doesn't change the version.
            if (CurrentItemPanel.Opacity == targetOpacity)
                return;

            CurrentItemPanel.Opacity = targetOpacity;
            TotalPanel.Opacity = 1 - targetOpacity;

            double previousHeight = HeaderHeight;
            UpdateHeaderHeight();

            if (_areAnimationsEnabled)
                AnimateHeaderHeight(previousHeight, HeaderGrid.Height);
        }

        private void UpdateHeaderHeight()
            => HeaderGrid.Height = ViewModel?.IsOverviewCompact ?? false
                ? CurrentItemPanel.ActualHeight
                : TotalPanel.ActualHeight;

        private void AnimateHeaderHeight(double from, double to)
        {
            DoubleAnimation animation = new()
            {
                From = from,
                To = to,
                Duration = _transitionDuration,
                EasingFunction = new CubicEase { EasingMode = EasingMode.EaseOut },
                EnableDependentAnimation = true,
                // The height is already set to the final value, which is used again once the animation is completed.
                FillBehavior = FillBehavior.Stop
            };

            Storyboard.SetTarget(animation, HeaderGrid);
            Storyboard.SetTargetProperty(animation, nameof(Height));

            _resizeStoryboard?.Stop();
            _resizeStoryboard = new Storyboard { Children = { animation } };
            _resizeStoryboard.Begin();

            // Apply the first value now, as the final height would be displayed for one frame otherwise.
            _resizeStoryboard.SeekAlignedToLastTick(TimeSpan.Zero);
        }

        private void BreakdownBar_SectionClicked(object? sender, Guid id) => ItemClicked?.Invoke(this, id);
    }
}
