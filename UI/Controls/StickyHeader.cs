using Microsoft.UI.Composition;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Hosting;
using global::Windows.Foundation;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Keeps the header of a card visible at the top of a scroll viewer until the whole card is scrolled out of view.
    /// </summary>
    internal static class StickyHeader
    {
        /// <summary>
        /// Makes a header sticky. Has to be called once, after the elements are loaded.
        /// </summary>
        /// <param name="scrollViewer">The scroll viewer containing the card.</param>
        /// <param name="card">The card containing the header.</param>
        /// <param name="header">
        /// The header at the top of the card. It needs an opaque background and a higher <c>Canvas.ZIndex</c>
        /// than the rest of the card, as the content scrolls below it.
        /// </param>
        public static void Attach(ScrollViewer scrollViewer, FrameworkElement card, FrameworkElement header)
        {
            // An animation of the compositor follows the scroll position without any delay.
            ElementCompositionPreview.SetIsTranslationEnabled(header, true);
            Visual visual = ElementCompositionPreview.GetElementVisual(header);

            ExpressionAnimation animation = visual.Compositor.CreateExpressionAnimation(
                "Clamp(-scroll.Translation.Y - cardTop, 0, maxOffset)");
            animation.SetReferenceParameter("scroll", ElementCompositionPreview.GetScrollViewerManipulationPropertySet(scrollViewer));

            card.SizeChanged += (_, _) => Update();
            header.SizeChanged += (_, _) => Update();

            // The position of the card changes if something above it is resized.
            if (scrollViewer.Content is FrameworkElement content && content != card)
                content.SizeChanged += (_, _) => Update();

            Update();

            void Update()
            {
                double cardTop = card.TransformToVisual(scrollViewer).TransformPoint(new Point()).Y + scrollViewer.VerticalOffset;

                animation.SetScalarParameter("cardTop", (float)cardTop);
                animation.SetScalarParameter("maxOffset", (float)Math.Max(0, card.ActualHeight - header.ActualHeight));
                visual.StartAnimation("Translation.Y", animation);
            }
        }
    }
}
