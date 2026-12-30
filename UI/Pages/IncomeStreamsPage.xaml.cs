using global::Windows.Foundation;
using Microsoft.UI.Dispatching;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Navigation;
using PersFinanceManager.UI.Dialogs;
using PersFinanceManager.UI.ViewModels;

namespace PersFinanceManager.UI.Pages
{
    /// <summary>
    /// Lets the user manage the income streams. They are scrolled behind the overview, which is compact unless the page
    /// is scrolled to the top.
    /// </summary>
    public sealed partial class IncomeStreamsPage : Page
    {
        /// <summary>
        /// Space between the overview and the income stream below it. Same as between the income streams.
        /// </summary>
        private const double SPACING = 16;

        /// <summary>
        /// Scroll positions closer together than this are treated as equal.
        /// </summary>
        private const double SCROLL_TOLERANCE = 1;

        /// <summary>
        /// The income stream the user jumped to. It stays the current one until the user scrolls,
        /// even if the end of the page is reached before it is at the top.
        /// </summary>
        private IncomeStreamViewModel? _jumpTarget;

        private double _jumpOffset;
        private bool _isJumping;

        public IncomeStreamsViewModel ViewModel { get; }

        public IncomeStreamsPage()
        {
            ViewModel = new IncomeStreamsViewModel(new DialogService(this));
            InitializeComponent();

            // The positions are only known after the layout is updated.
            ViewModel.Streams.CollectionChanged += (_, _)
                => DispatcherQueue.TryEnqueue(DispatcherQueuePriority.Low, UpdateCurrentStream);
        }

        //   ---   Navigation   ---

        protected override async void OnNavigatedTo(NavigationEventArgs e)
        {
            base.OnNavigatedTo(e);
            await ViewModel.ActivateAsync();
        }

        protected override void OnNavigatedFrom(NavigationEventArgs e)
        {
            base.OnNavigatedFrom(e);
            ViewModel.Deactivate();
        }

        //   ---   Event Handlers   ---

        private void PageScrollViewer_ViewChanged(object? sender, ScrollViewerViewChangedEventArgs e)
        {
            if (!e.IsIntermediate)
                _isJumping = false;

            UpdateCurrentStream();
        }

        private void ContentPanel_SizeChanged(object sender, SizeChangedEventArgs e) => UpdateCurrentStream();

        private void Overview_SizeChanged(object sender, SizeChangedEventArgs e)
        {
            double height = Math.Max(0, Overview.ExpandedHeight + SPACING - PageScrollViewer.Margin.Top);

            // Only change the space at the top of the page, as the income streams would move while scrolling otherwise.
            // This is also called while the overview is animated, when rounding causes tiny differences.
            if (ViewModel.IsOverviewExpanded && !(Math.Abs(OverviewSpacer.Height - height) < SCROLL_TOLERANCE))
                OverviewSpacer.Height = height;

            UpdateCurrentStream();
        }

        private void Overview_StreamClicked(object? sender, Guid id)
        {
            if (ViewModel.Streams.FirstOrDefault(stream => stream.Id == id) is IncomeStreamViewModel stream)
                JumpTo(stream);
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

        //   ---   Private Methods   ---

        private void JumpTo(IncomeStreamViewModel stream)
        {
            double distance = GetTop(stream) - Overview.CompactHeight - SPACING;

            _jumpTarget = stream;
            _jumpOffset = Math.Clamp(PageScrollViewer.VerticalOffset + distance, 0, PageScrollViewer.ScrollableHeight);
            _isJumping = Math.Abs(PageScrollViewer.VerticalOffset - _jumpOffset) > SCROLL_TOLERANCE
                && PageScrollViewer.ChangeView(null, _jumpOffset, null);

            UpdateCurrentStream();
        }

        private void UpdateCurrentStream()
        {
            double offset = PageScrollViewer.VerticalOffset;

            if (_jumpTarget is not null
                && (!ViewModel.Streams.Contains(_jumpTarget)
                    || (!_isJumping && Math.Abs(offset - _jumpOffset) > SCROLL_TOLERANCE)))
            {
                _jumpTarget = null;
            }

            if (!_isJumping && offset <= SCROLL_TOLERANCE)
                ViewModel.CurrentStream = null;
            else
                ViewModel.CurrentStream = _jumpTarget ?? GetTopStream();
        }

        /// <summary>
        /// Gets the income stream that is displayed directly below the overview.
        /// </summary>
        private IncomeStreamViewModel? GetTopStream()
        {
            double limit = Overview.CompactHeight + SPACING + SCROLL_TOLERANCE;

            return ViewModel.Streams.LastOrDefault(stream => GetTop(stream) <= limit) ?? ViewModel.Streams.FirstOrDefault();
        }

        /// <summary>
        /// Gets the vertical position of an income stream relative to the overview.
        /// </summary>
        private double GetTop(IncomeStreamViewModel stream)
            => StreamsControl.ContainerFromItem(stream) is UIElement container
                ? container.TransformToVisual(Overview).TransformPoint(new Point()).Y
                : double.PositiveInfinity;
    }
}
