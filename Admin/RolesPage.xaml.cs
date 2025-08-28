using System;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;
using Kiosk_Application.Data;

namespace Kiosk_Application
{

    public partial class RolesPage : Page
    {
        private ObservableCollection<Roles> _roles = new();
        public RolesPage()
        {
            InitializeComponent();
            dgRoles.ItemsSource = _roles;
            LoadRoles();
        }

        private void LoadRoles()
        {
            var dt = DatabaseHelper.ExecuteQuery("SELECT * FROM Roles");
            dgRoles.ItemsSource = dt.DefaultView;
        }


        private void AddRole_Click(object sender, RoutedEventArgs e)
        {
            var inputWindow = new AddRoles(); // custom dialog
            if (inputWindow.ShowDialog() == true)
            {
                string sql = "INSERT INTO Roles (RoleName, Description,CreatedAt) VALUES (@RoleName, @Description, @CreatedAt)";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@RoleName", inputWindow.RoleName),
                    new SqlParameter("@Description", (object)inputWindow.Description ?? DBNull.Value),
                    new SqlParameter("@RoleName", DateTime.Now),
                };
                DatabaseHelper.ExecuteNonQuery(sql, parameters);
            }
            LoadRoles();
        }

        private void DeleteRole_Click(object sender, RoutedEventArgs e)
        {
            if (dgRoles.SelectedItem is Roles selected)
            {
                string sql = "DELETE FROM Roles WHERE PermissionId = @Id";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", selected.RoleId)
                };
                DatabaseHelper.ExecuteNonQuery(sql, parameters);
                _roles.Remove(selected);
            }
        }

    }

    public class Roles
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; } = string.Empty;
        public string Description { get; set; }        
        public DateTime CreatedAT { get; set; }
    }
}