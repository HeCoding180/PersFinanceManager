using global::Windows.Foundation;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Animation;
using PersFinanceManager.UI.ViewModels;
using System.Collections.Specialized;
using global::Windows.UI.ViewManagement;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Displays a list of recurring incomes or expenses. They are scrolled behind the overview, which is compact unless
    /// the list is scrolled to the top.
    /// </summary>
    public sealed partial class RecurringItemsView : UserControl
    {
        public static readonly DependencyProperty ViewModelProperty = DependencyProperty.Register(
            nameof(ViewModel), typeof(RecurringItemsViewModel), typeof(RecurringItemsView),
            new PropertyMetadata(null, (sender, e) => ((RecurringItemsView)sender).OnViewModelChanged(e)));

        public static readonly DependencyProperty ItemTemplateProperty = DependencyProperty.Register(
            nameof(ItemTemplate), typeof(DataTemplate), typeof(RecurringItemsView), new PropertyMetadata(null));

        public static readonly DependencyProperty MonthlyHeaderProperty = DependencyProperty.Register(
            nameof(MonthlyHeader), typeof(string), typeof(RecurringItemsView), new PropertyMetadata(""));

        public static readonly DependencyProperty YearlyHeaderProperty = DependencyProperty.Register(
            nameof(YearlyHeader), typeof(string), typeof(RecurringItemsView), new PropertyMetadata(""));

        public static readonly DependencyProperty ShareFormatProperty = DependencyProperty.Register(
            nameof(ShareFormat), typeof(string), typeof(RecurringItemsView), new PropertyMetadata(""));

        public static readonly DependencyProperty AddTextProperty = DependencyProperty.Register(
            nameof(AddText), typeof(string), typeof(RecurringItemsView), new PropertyMetadata(""));

        /// <summary>
        /// Space between the overview and the item below it. Same as between the items.
        /// </summary>
        private const double SPACING = 16;

        /// <summary>
        /// Scroll positions closer together than this are treated as equal.
        /// </summary>
        private const double SCROLL_TOLERANCE = 1;

        /// <summary>
        /// The item the user jumped to. It stays the current one until the user scrolls,
        /// even if the end of the page is reached before it is at the top.
        /// </summary>
        private RecurringItemViewModel? _jumpTarget;

        private double _jumpOffset;
        private bool _isJumping;

        /// <summary>
        /// If the view isn't scrolled for this long, the scrolling is completed or wasn't necessary.
        /// </summary>
        private static readonly TimeSpan _scrollTimeout = TimeSpan.FromMilliseconds(150);

        private static readonly TimeSpan _highlightDuration = TimeSpan.FromMilliseconds(900);

        /// <summary>
        /// The user can turn off animations in the Windows settings.
        /// </summary>
        private readonly bool _areAnimationsEnabled = new UISettings().AnimationsEnabled;

        private readonly DispatcherQueueTimer _highlightTimer;

        /// <summary>
        /// The item to highlight as soon as the scrolling is completed.
        /// </summary>
        private RecurringItemViewModel? _highlightTarget;

        private Storyboard? _highlightStoryboard;

        public RecurringItemsView()
        {
            InitializeComponent();

            _highlightTimer = DispatcherQueue.CreateTimer();
            _highlightTimer.Interval = _scrollTimeout;
            _highlightTimer.IsRepeating = false;

            Loaded += (_, _) => ObserveHighlightTimer();
            Unloaded += (_, _) => StopHighlightTimer();
        }

        //   ---   Properties   ---

        public RecurringItemsViewModel? ViewModel
        {
            get => (RecurringItemsViewModel?)GetValue(ViewModelProperty);
            set => SetValue(ViewModelProperty, value);
        }

        /// <summary>
        /// Gets or sets how an item is displayed.
        /// </summary>
        public DataTemplate? ItemTemplate
        {
            get => (DataTemplate?)GetValue(ItemTemplateProperty);
            set => SetValue(ItemTemplateProperty, value);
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
        /// Gets or sets the description of the button that adds an item.
        /// </summary>
        public string AddText
        {
            get => (string)GetValue(AddTextProperty);
            set => SetValue(AddTextProperty, value);
        }

        //   ---   Event Handlers   ---

        private void OnViewModelChanged(DependencyPropertyChangedEventArgs e)
        {
            if (e.OldValue is RecurringItemsViewModel oldViewModel)
            {
                oldViewModel.Items.CollectionChanged -= Items_CollectionChanged;
                oldViewModel.ItemMoved -= ViewModel_ItemMoved;
            }

            if (e.NewValue is RecurringItemsViewModel newViewModel)
            {
                newViewModel.Items.CollectionChanged += Items_CollectionChanged;
                newViewModel.ItemMoved += ViewModel_ItemMoved;
            }
        }

        /// <remarks>
        /// The positions are only known after the layout is updated.
        /// </remarks>
        private void Items_CollectionChanged(object? sender, NotifyCollectionChangedEventArgs e)
            => DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, UpdateCurrentItem);

        /// <summary>
        /// Keeps the moved item in view, so the user doesn't lose track of it.
        /// </summary>
        private void ViewModel_ItemMoved(object? sender, RecurringItemViewModel item)
            => DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, () =>
            {
                ItemsList.UpdateLayout();
                (ItemsList.ContainerFromItem(item) as UIElement)?.StartBringIntoView();
                HighlightAfterScrolling(item);
            });

        private void ItemsList_GotFocus(object sender, RoutedEventArgs e)
        {
            DependencyObject? element = e.OriginalSource as DependencyObject;

            while (element is not null && element != ItemsList)
            {
                if (ViewModel is not null && ItemsList.ItemFromContainer(element) is RecurringItemViewModel item)
                {
                    ViewModel.FocusedItem = item;
                    return;
                }

                element = VisualTreeHelper.GetParent(element);
            }
        }

        private void PageScrollViewer_ViewChanged(object? sender, ScrollViewerViewChangedEventArgs e)
        {
            if (!e.IsIntermediate)
                _isJumping = false;

            // Wait until the scrolling is completed.
            if (_highlightTarget is not null)
                _highlightTimer.Start();

            UpdateCurrentItem();
        }

        private void ContentPanel_SizeChanged(object sender, SizeChangedEventArgs e) => UpdateCurrentItem();

        private void Overview_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            double height = Math.Max(0, Overview.ExpandedHeight + SPACING - PageScrollViewer.Margin.Top);

            // Only change the space at the top of the page, as the items would move while scrolling otherwise.
            // This is also called while the overview is animated, when rounding causes tiny differences.
            if (ViewModel?.IsOverviewExpanded == true && !(Math.Abs(OverviewSpacer.Height - height) < SCROLL_TOLERANCE))
                OverviewSpacer.Height = height;

            UpdateCurrentItem();
        }

        private void Overview_ItemClicked(object? sender, Guid id)
        {
            if (ViewModel?.Items.FirstOrDefault(item => item.Id == id) is RecurringItemViewModel item)
                JumpTo(item);
        }

        /// <remarks>
        /// The overview is not part of the scroll viewer, so scrolling would not work while pointing at it otherwise.
        /// </remarks>
        private void Overview_PointerWheelChanged(object sender, PointerRoutedEventArgs e)
        {
            int delta = e.GetCurrentPoint(Overview).Properties.MouseWheelDelta;
            PageScrollViewer.ChangeView(null, PageScrollViewer.VerticalOffset - delta, null);
            e.Handled = true;
        }

        /// <remarks>
        /// Includes the space covered by the overview, so a control focused with the keyboard is not hidden behind it.
        /// </remarks>
        private void ContentPanel_BringIntoViewRequested(UIElement sender, BringIntoViewRequestedEventArgs args)
        {
            Rect target = args.TargetRect;
            double covered = Overview.CompactHeight - PageScrollViewer.Margin.Top;

            args.TargetRect = new Rect(target.X, target.Y - covered, target.Width, target.Height + covered);
        }

        private void HighlightTimer_Tick(DispatcherQueueTimer sender, object args) => ShowHighlight();

        //   ---   Private Methods   ---

        private void ObserveHighlightTimer()
        {
            _highlightTimer.Tick -= HighlightTimer_Tick;
            _highlightTimer.Tick += HighlightTimer_Tick;
        }

        /// <remarks>
        /// The timer and this control keep each other in memory while the event is handled, and with them the whole page.
        /// </remarks>
        private void StopHighlightTimer()
        {
            // Unloaded can be raised late, after the control was already loaded again.
            if (IsLoaded)
                return;

            _highlightTimer.Stop();
            _highlightTimer.Tick -= HighlightTimer_Tick;
            _highlightTarget = null;
        }

        private void JumpTo(RecurringItemViewModel item)
        {
            // Relative to the content, as this doesn't change if the page is still being scrolled.
            double top = PageScrollViewer.Margin.Top + GetTop(item, ContentPanel);
            double offset = top - Overview.CompactHeight - SPACING;

            _jumpTarget = item;
            _jumpOffset = Math.Clamp(offset, 0, PageScrollViewer.ScrollableHeight);
            _isJumping = Math.Abs(PageScrollViewer.VerticalOffset - _jumpOffset) > SCROLL_TOLERANCE
                && PageScrollViewer.ChangeView(null, _jumpOffset, null);

            UpdateCurrentItem();
            HighlightAfterScrolling(item);
        }

        private void HighlightAfterScrolling(RecurringItemViewModel item)
        {
            _highlightTarget = item;
            _highlightTimer.Start();
        }

        /// <summary>
        /// Flashes the border of the item once, so it is clearly visible which one the view jumped to.
        /// </summary>
        private void ShowHighlight()
        {
            RecurringItemViewModel? item = _highlightTarget;
            _highlightTarget = null;

            // The item could have been deleted in the meantime.
            if (item is null || ItemsList.ContainerFromItem(item) is not FrameworkElement container)
                return;

            _highlightStoryboard?.Stop();

            // The container includes the space below the item.
            HighlightBorder.Margin = new Thickness(0, GetTop(item, ItemsList), 0, 0);
            HighlightBorder.Height = Math.Max(0, container.ActualHeight - SPACING);
            HighlightBorder.Visibility = Visibility.Visible;

            Storyboard storyboard = new() { Children = { CreateHighlightAnimation() } };
            storyboard.Completed += (_, _) =>
            {
                if (storyboard == _highlightStoryboard)
                    HighlightBorder.Visibility = Visibility.Collapsed;
            };

            _highlightStoryboard = storyboard;
            storyboard.Begin();
        }

        private DoubleAnimationUsingKeyFrames CreateHighlightAnimation()
        {
            DoubleAnimationUsingKeyFrames animation = new() { Duration = _highlightDuration };

            if (_areAnimationsEnabled)
            {
                double[] opacities = [0, 1, 1, 0];

                for (int i = 0; i < opacities.Length; i++)
                {
                    animation.KeyFrames.Add(new LinearDoubleKeyFrame
                    {
                        KeyTime = KeyTime.FromTimeSpan(_highlightDuration * i / (opacities.Length - 1)),
                        Value = opacities[i]
                    });
                }
            }
            else
            {
                // Only show the border for a moment without fading.
                animation.KeyFrames.Add(new DiscreteDoubleKeyFrame { KeyTime = KeyTime.FromTimeSpan(TimeSpan.Zero), Value = 1 });
            }

            Storyboard.SetTarget(animation, HighlightBorder);
            Storyboard.SetTargetProperty(animation, nameof(Opacity));
            return animation;
        }

        private void UpdateCurrentItem()
        {
            if (ViewModel is null)
                return;

            double offset = PageScrollViewer.VerticalOffset;

            if (_jumpTarget is not null
                && (!ViewModel.Items.Contains(_jumpTarget)
                    || (!_isJumping && Math.Abs(offset - _jumpOffset) > SCROLL_TOLERANCE)))
            {
                _jumpTarget = null;
            }

            if (!_isJumping && offset <= SCROLL_TOLERANCE)
                ViewModel.CurrentItem = null;
            else
                ViewModel.CurrentItem = _jumpTarget ?? GetTopItem(ViewModel.Items);
        }

        /// <summary>
        /// Gets the item that is displayed directly below the overview.
        /// </summary>
        private RecurringItemViewModel? GetTopItem(IReadOnlyList<RecurringItemViewModel> items)
        {
            double limit = Overview.CompactHeight + SPACING + SCROLL_TOLERANCE;

            return items.LastOrDefault(item => GetTop(item, Overview) <= limit) ?? items.FirstOrDefault();
        }

        /// <summary>
        /// Gets the vertical position of an item relative to another element.
        /// </summary>
        private double GetTop(RecurringItemViewModel item, UIElement reference)
            => ItemsList.ContainerFromItem(item) is UIElement container
                ? container.TransformToVisual(reference).TransformPoint(new Point()).Y
                : double.PositiveInfinity;
    }
}
