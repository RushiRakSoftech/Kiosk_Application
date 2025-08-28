using System.Windows;
using System.Windows.Controls;

namespace Kiosk_Application
{
    public partial class AddRoles : Window
    {
        public string RoleName { get; private set; } = string.Empty;
        public string Description { get; private set; }

        public AddRoles()
        {
            InitializeComponent();
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRoleName.Text))
            {
                MessageBox.Show("Role Name is required.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            RoleName = txtRoleName.Text.Trim();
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