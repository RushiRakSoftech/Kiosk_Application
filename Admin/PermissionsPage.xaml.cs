using System;
using Microsoft.Data.SqlClient;
using System.Collections.ObjectModel;
using System.Configuration;
using System.Windows;
using System.Windows.Controls;
using Kiosk_Application.Data;

namespace Kiosk_Application
{
    public partial class PermissionsPage : Page
    {
        private ObservableCollection<Permission> _permissions = new();

        public PermissionsPage()
        {
            InitializeComponent();
            dgPermissions.ItemsSource = _permissions;
            LoadPermissions();
        }

        private void LoadPermissions()
        {
            _permissions.Clear();
            using var reader = DatabaseHelper.UseExecuteReader("SELECT PermissionId, PermissionName, Description FROM Permissions");

            while (reader.Read())
            {
                _permissions.Add(new Permission
                {
                    PermissionId = reader.GetInt32(0),
                    PermissionName = reader.GetString(1),
                    Description = reader.IsDBNull(2) ? null : reader.GetString(2)
                });
            }
        }

        private void AddPermission_Click(object sender, RoutedEventArgs e)
        {
            var inputWindow = new AddPermissionPage(); // custom dialog
            if (inputWindow.ShowDialog() == true)
            {
                string sql = "INSERT INTO Permissions (PermissionName, Description) VALUES (@PermissionName, @Description)";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@PermissionName", inputWindow.PermissionName),
                    new SqlParameter("@Description", (object)inputWindow.Description ?? DBNull.Value)
                };
                DatabaseHelper.ExecuteNonQuery(sql,parameters);                
            }
            LoadPermissions();
        }

        private void DeletePermission_Click(object sender, RoutedEventArgs e)
        {
            if (dgPermissions.SelectedItem is Permission selected)
            {
                 string sql = "DELETE FROM Permissions WHERE PermissionId = @Id";
                SqlParameter[] parameters = new SqlParameter[]
                {
                    new SqlParameter("@Id", selected.PermissionId)                    
                };
                DatabaseHelper.ExecuteNonQuery(sql,parameters); 
                _permissions.Remove(selected);
            }
        }
    }

     public class Permission
    {
        public int PermissionId { get; set; }
        public string PermissionName { get; set; } = string.Empty;
        public string Description { get; set; }
    }
}