using Microsoft.UI;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Controls.Primitives;
using Microsoft.UI.Xaml.Media;
using PersFinanceManager.Models;
using PersFinanceManager.Resources;
using PersFinanceManager.UI.Formatting;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Bar with a colored section for every part of a total. Hovering over a section shows its details.
    /// Clicking it raises <see cref="SectionClicked"/>.
    /// </summary>
    public sealed partial class BreakdownBar : UserControl
    {
        private const double SECTION_CORNER_RADIUS = 4;

        /// <summary>
        /// Keeps very small sections visible.
        /// </summary>
        private const double SECTION_MIN_WIDTH = 6;

        /// <summary>
        /// Space between the bar and the details of a section.
        /// </summary>
        private const double TOOL_TIP_SPACING = 8;

        private const double HIGHLIGHT_OPACITY = 0.25;

        /// <summary>
        /// Opacity of all other sections while one is selected.
        /// </summary>
        private const double UNSELECTED_OPACITY = 0.35;

        public static readonly DependencyProperty ItemsProperty = DependencyProperty.Register(
            nameof(Items), typeof(IReadOnlyList<BreakdownItem>), typeof(BreakdownBar),
            new PropertyMetadata(null, (sender, _) => ((BreakdownBar)sender).UpdateSections()));

        public static readonly DependencyProperty SelectedIdProperty = DependencyProperty.Register(
            nameof(SelectedId), typeof(Guid), typeof(BreakdownBar),
            new PropertyMetadata(Guid.Empty, (sender, _) => ((BreakdownBar)sender).UpdateSelection()));

        public static readonly DependencyProperty ShareFormatProperty = DependencyProperty.Register(
            nameof(ShareFormat), typeof(string), typeof(BreakdownBar),
            new PropertyMetadata("", (sender, _) => ((BreakdownBar)sender).UpdateSections()));

        public BreakdownBar()
        {
            InitializeComponent();
            ActualThemeChanged += (_, _) => UpdateSections();
        }

        /// <summary>
        /// Raised with the id of the item when the user clicks its section.
        /// </summary>
        public event EventHandler<Guid>? SectionClicked;

        /// <summary>
        /// Gets or sets the parts of the total, displayed from left to right.
        /// </summary>
        public IReadOnlyList<BreakdownItem>? Items
        {
            get => (IReadOnlyList<BreakdownItem>?)GetValue(ItemsProperty);
            set => SetValue(ItemsProperty, value);
        }

        /// <summary>
        /// Gets or sets the id of the item to emphasize, or <see cref="Guid.Empty"/> to display all of them equally.
        /// </summary>
        public Guid SelectedId
        {
            get => (Guid)GetValue(SelectedIdProperty);
            set => SetValue(SelectedIdProperty, value);
        }

        /// <summary>
        /// Gets or sets the text that describes the share of a section. <c>{0}</c> is replaced with the percentage.
        /// </summary>
        public string ShareFormat
        {
            get => (string)GetValue(ShareFormatProperty);
            set => SetValue(ShareFormatProperty, value);
        }

        private void UpdateSections()
        {
            SectionsGrid.Children.Clear();
            SectionsGrid.ColumnDefinitions.Clear();

            IReadOnlyList<BreakdownItem> items = Items ?? [];

            for (int i = 0; i < items.Count; i++)
            {
                SectionsGrid.ColumnDefinitions.Add(new ColumnDefinition
                {
                    Width = new GridLength(items[i].Share, GridUnitType.Star),
                    MinWidth = SECTION_MIN_WIDTH
                });

                double left = i == 0 ? SECTION_CORNER_RADIUS : 0;
                double right = i == items.Count - 1 ? SECTION_CORNER_RADIUS : 0;

                Border section = CreateSection(items[i], new CornerRadius(left, right, right, left));
                Grid.SetColumn(section, i);
                SectionsGrid.Children.Add(section);
            }

            UpdateSelection();
        }

        private void UpdateSelection()
        {
            foreach (FrameworkElement section in SectionsGrid.Children.Cast<FrameworkElement>())
                section.Opacity = SelectedId == Guid.Empty || SelectedId.Equals(section.Tag) ? 1 : UNSELECTED_OPACITY;
        }

        private Border CreateSection(BreakdownItem item, CornerRadius cornerRadius)
        {
            Border highlight = new()
            {
                Background = new SolidColorBrush(Colors.White),
                CornerRadius = cornerRadius,
                Opacity = 0
            };

            Border section = new()
            {
                Background = ItemColors.CreateBrush(item.ColorIndex, ActualTheme),
                CornerRadius = cornerRadius,
                Child = highlight,
                Tag = item.Id
            };

            ToolTip toolTip = new()
            {
                Content = CreateDetails(item),
                Placement = PlacementMode.Bottom,
                VerticalOffset = TOOL_TIP_SPACING
            };

            ToolTipService.SetToolTip(section, toolTip);

            // Open the tool tip directly, as it would only appear after a delay otherwise.
            section.PointerEntered += (_, _) =>
            {
                highlight.Opacity = HIGHLIGHT_OPACITY;
                toolTip.IsOpen = true;
            };

            section.Tapped += (_, _) => SectionClicked?.Invoke(this, item.Id);
            section.PointerExited += (_, _) => EndHover();
            section.PointerCanceled += (_, _) => EndHover();
            section.Unloaded += (_, _) => EndHover();

            return section;

            void EndHover()
            {
                highlight.Opacity = 0;
                toolTip.IsOpen = false;
            }
        }

        private StackPanel CreateDetails(BreakdownItem item)
        {
            StackPanel details = new() { Spacing = 2 };

            details.Children.Add(new TextBlock
            {
                Text = item.Name,
                Style = (Style)Application.Current.Resources["BodyStrongTextBlockStyle"]
            });

            details.Children.Add(new TextBlock { Text = string.Format(ShareFormat, item.Share.ToString("P1")) });

            if (item.YearlyAmount is decimal yearlyAmount)
            {
                details.Children.Add(new TextBlock { Text = Format("MonthlyText", AmountFormatter.Format(item.MonthlyAmount)) });
                details.Children.Add(new TextBlock { Text = Format("YearlyText", AmountFormatter.Format(yearlyAmount)) });
            }
            else
            {
                details.Children.Add(new TextBlock { Text = AmountFormatter.Format(item.MonthlyAmount) });
            }

            return details;
        }

        private static string Format(string name, string value)
            => string.Format(ResourceManager.GetString($"BreakdownBar/{name}"), value);
    }
}
