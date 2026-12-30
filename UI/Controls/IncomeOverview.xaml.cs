using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media.Animation;
using PersFinanceManager.UI.ViewModels;
using System.ComponentModel;
using global::Windows.UI.ViewManagement;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Card with the total income and its sources.
    /// The compact version displays the current income stream instead of the total.
    /// </summary>
    public sealed partial class IncomeOverview : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(IncomeStreamsViewModel), typeof(IncomeOverview),
            new PropertyMetadata(null, (sender, e) => ((IncomeOverview)sender).OnViewModelChanged(e)));

        private static readonly TimeSpan _transitionDuration = TimeSpan.FromMilliseconds(200);

        /// <summary>
        /// The user can turn off animations in the Windows settings.
        /// </summary>
        private readonly bool _areAnimationsEnabled = new UISettings().AnimationsEnabled;

        private Storyboard? _resizeStoryboard;

        public IncomeOverview()
        {
            InitializeComponent();

            if (_areAnimationsEnabled)
            {
                TotalPanel.OpacityTransition = new ScalarTransition { Duration = _transitionDuration };
                CurrentStreamPanel.OpacityTransition = new ScalarTransition { Duration = _transitionDuration };
            }

            TotalPanel.SizeChanged += (_, _) => UpdateHeaderHeight();
            CurrentStreamPanel.SizeChanged += (_, _) => UpdateHeaderHeight();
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

        /// <summary>
        /// Gets the height of the expanded version, regardless of which one is displayed.
        /// </summary>
        public double ExpandedHeight => ActualHeight - HeaderGrid.ActualHeight + TotalPanel.ActualHeight;

        /// <summary>
        /// Gets the height of the compact version, regardless of which one is displayed.
        /// </summary>
        public double CompactHeight => ActualHeight - HeaderGrid.ActualHeight + CurrentStreamPanel.ActualHeight;

        private void OnViewModelChanged(DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is IncomeStreamsViewModel oldViewModel)
                oldViewModel.PropertyChanged -= ViewModel_PropertyChanged;

            if (e.NewValue is IncomeStreamsViewModel newViewModel)
                newViewModel.PropertyChanged += ViewModel_PropertyChanged;

            UpdateVersion();
        }

        private void ViewModel_PropertyChanged(object? sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IncomeStreamsViewModel.IsOverviewCompact))
                UpdateVersion();
        }

        /// <summary>
        /// Fades to the version that should be displayed.
        /// </summary>
        private void UpdateVersion()
        {
            bool isCompact = ViewModel?.IsOverviewCompact ?? false;
            double targetOpacity = isCompact ? 1 : 0;

            // Also called when another income stream becomes the current one, which doesn't change the version.
            if (CurrentStreamPanel.Opacity == targetOpacity)
                return;

            CurrentStreamPanel.Opacity = targetOpacity;
            TotalPanel.Opacity = 1 - targetOpacity;

            double previousHeight = HeaderGrid.ActualHeight;
            UpdateHeaderHeight();

            if (_areAnimationsEnabled)
                AnimateHeaderHeight(previousHeight, HeaderGrid.Height);
        }

        private void UpdateHeaderHeight()
            => HeaderGrid.Height = ViewModel?.IsOverviewCompact ?? false
                ? CurrentStreamPanel.ActualHeight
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
        }

        private void IncomeBreakdownBar_SectionClicked(object? sender, Guid id) => StreamClicked?.Invoke(this, id);
    }
}
