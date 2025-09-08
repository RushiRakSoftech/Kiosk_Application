using System.Windows;
using System.Windows.Controls;
using Kiosk_Application.Data;
using System.Collections.ObjectModel;
using Kiosk_Application.Model;

namespace Kiosk_Application
{
    public partial class ManageUsersPage : Page
    {
        private int CurrentUserId = 1;
        public ObservableCollection<User> _users { get; set; }
        public ManageUsersPage()
        {
            InitializeComponent();
            dgUsers.ItemsSource = _users;
            LoadUsers();
        }

        private void LoadUsers()
        {
            dgUsers.ItemsSource = DatabaseHelper.GetUsers();
        }

        private void EditUser_Click(object sender, RoutedEventArgs e)
        {
            var user = (sender as FrameworkElement)?.DataContext as User;
            if (user != null)
            {               
               NavigationService.Navigate(new EditUserPage(user));
            }
        }
        private void DeleteUser_Click(object sender, RoutedEventArgs e)
        {
            var user = (sender as FrameworkElement)?.DataContext as User;
            if (user != null)
            {
                    var result = MessageBox.Show($"Are you sure you want to delete {user.FullName}?",
                                                "Confirm Delete",
                                                MessageBoxButton.YesNo,
                                                MessageBoxImage.Warning);

                if (result == MessageBoxResult.Yes)
                {
                    string output = DatabaseHelper.DeleteUser(user.UserId, user.UserName, CurrentUserId);              
                    if (output=="Success")
                    {
                        MessageBox.Show("User deleted successfully.");
                        LoadUsers();
                    }
                    else
                    {
                        MessageBox.Show("Error: " + output);
                    }
                }
            }
        }


    }
}