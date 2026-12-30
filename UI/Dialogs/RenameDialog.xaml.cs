using Microsoft.UI.Xaml.Controls;
using PersFinanceManager.Resources;

namespace PersFinanceManager.UI.Dialogs
{
    /// <summary>
    /// Dialog for changing a name.
    /// </summary>
    public sealed partial class RenameDialog : ContentDialog
    {
        public RenameDialog(string currentName)
        {
            InitializeComponent();

            PrimaryButtonText = ResourceManager.GetGenericString("Rename");
            CloseButtonText = ResourceManager.GetGenericString("Cancel");

            NameBox.Text = currentName;
            NameBox.SelectAll();
        }

        /// <summary>
        /// Gets the entered name.
        /// </summary>
        public string NewName => NameBox.Text.Trim();

        private void NameBox_TextChanged(object sender, TextChangedEventArgs e)
            => IsPrimaryButtonEnabled = NewName.Length > 0;
    }
}
