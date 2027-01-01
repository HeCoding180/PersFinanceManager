using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Input;
using Microsoft.UI.Xaml.Media;

namespace PersFinanceManager.UI.Controls
{
    /// <summary>
    /// Handles the text that is being typed into a <see cref="NumberBox"/>.
    /// </summary>
    public static class NumberBoxInput
    {
        /// <summary>
        /// Applies the text of the focused number box, which otherwise only happens once it loses the focus.
        /// </summary>
        /// <param name="root">The root of the window's content.</param>
        public static void Commit(XamlRoot root)
        {
            if (FocusManager.GetFocusedElement(root) is not TextBox textBox)
                return;

            DependencyObject? parent = textBox;

            while (parent is not null and not NumberBox)
                parent = VisualTreeHelper.GetParent(parent);

            // Setting the text validates it and updates the value immediately. Moving the focus would do that too late.
            if (parent is NumberBox numberBox)
                numberBox.Text = textBox.Text;
        }
    }
}
