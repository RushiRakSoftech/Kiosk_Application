using System; 
using System.Windows;
using System.Windows.Controls;
using System.Data.SqlClient;
using System.Configuration;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
//using System.Data.SqlClient;
using System.Data.OleDb;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Kiosk_Application
{
    public partial class UserCreationPage : Page
    {
        public UserCreationPage()
        {
            InitializeComponent();
            LoadRoles();
        }

        private void LoadRoles()
        {
            // Example: Load roles from database
            var roles = new List<Role>();
            string connStr = "Server=LAPTOP-AEOVSLPM\\MSSQLSERVERDB;Database=kiosk;User Id=sa;Password=SQL@2021;Encrypt=True;TrustServerCertificate=True;";
            //ConfigurationManager.ConnectionStrings["MyDb"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlCommand cmd = new SqlCommand("SELECT RoleId, RoleName FROM Roles", conn);
                SqlDataReader reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    roles.Add(new Role
                    {
                        RoleId = reader.GetInt32(0),
                        RoleName = reader.GetString(1)
                    });
                }
            }

            cmbRole.ItemsSource = roles;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Password;
            int roleId = (int)cmbRole.SelectedValue;

            // TODO: Hash password before saving
            string connStr = ConfigurationManager.ConnectionStrings["MyDb"].ConnectionString;

            using (SqlConnection conn = new SqlConnection(connStr))
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();

                try
                {
                    // Insert user
                    string sqlUser = @"INSERT INTO Users (Username, PasswordHash, FullName, Email, PhoneNumber, CreatedAt)
                                       VALUES (@Username, @PasswordHash, @FullName, @Email, @Phone, GETDATE());
                                       SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdUser = new SqlCommand(sqlUser, conn, tx);
                    cmdUser.Parameters.AddWithValue("@Username", username);
                    //cmdUser.Parameters.AddWithValue("@PasswordHash", password); // Hash here!
                    cmdUser.Parameters.AddWithValue("@PasswordHash", ComputeSha256Hash(password)); // Hash here!
                    cmdUser.Parameters.AddWithValue("@FullName", fullName);
                    cmdUser.Parameters.AddWithValue("@Email", email);
                    cmdUser.Parameters.AddWithValue("@Phone", phone);

                    int userId = Convert.ToInt32(cmdUser.ExecuteScalar());

                    // Assign role
                    string sqlRole = @"INSERT INTO UserRoles (UserId, RoleId) VALUES (@UserId, @RoleId)";
                    SqlCommand cmdRole = new SqlCommand(sqlRole, conn, tx);
                    cmdRole.Parameters.AddWithValue("@UserId", userId);
                    cmdRole.Parameters.AddWithValue("@RoleId", roleId);
                    cmdRole.ExecuteNonQuery();

                    tx.Commit();
                    MessageBox.Show("User created successfully!");
                }
                catch
                {
                    tx.Rollback();
                    MessageBox.Show("Error creating user.");
                }
            }
        }

        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
        }
        
        private static string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
    }

    public class Role
    {
        public int RoleId { get; set; }
        public string RoleName { get; set; }
    }
}