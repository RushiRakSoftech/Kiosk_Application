using System.Data;
using System.Windows;
using System.Windows.Controls;
using Kiosk_Application.Data;
using System.Data.SqlClient;

namespace Kiosk_Application
{
    public partial class ManageUsersPage : Page
    {       
        public ManageUsersPage()
        {
            InitializeComponent();           
            LoadUsers();
        }

        private void LoadUsers()
        {
            string query = @"SELECT u.UserId, u.Username, u.FullName, u.Email, 
                             ISNULL(r.RoleName, 'No Role') AS Role 
                             FROM Users u
                             LEFT JOIN UserRoles ur ON u.UserId = ur.UserId
                             LEFT JOIN Roles r ON ur.RoleId = r.RoleId";

           DataTable dt = DatabaseHelper.ExecuteQuery(query);
           dgUsers.ItemsSource = dt.DefaultView;
        }
    }
}