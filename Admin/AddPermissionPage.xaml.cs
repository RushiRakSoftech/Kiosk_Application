using System.Windows;
using System.Windows.Controls;

namespace Kiosk_Application
{
    public partial class AddPermissionPage : Window
    {
        public string PermissionName { get; private set; } = string.Empty;
        public string Description { get; private set; }

        public AddPermissionPage()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPermissionName.Text))
            {
                MessageBox.Show("Permission Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            PermissionName = txtPermissionName.Text.Trim();
            Description = txtDescription.Text;
            //string.IsNullOrWhiteSpace(txtDescription.Text) ? null : txtDescription.Text.Trim();

            DialogResult = true;
            Close();
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            DialogResult = false;
            Close();
        }
    }
}