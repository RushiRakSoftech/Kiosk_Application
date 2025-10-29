using System;
using System.Windows;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Collections.Generic;
using Kiosk_Application.Model;
using Kiosk_Application.Data;

namespace Kiosk_Application
{    
    public partial class EditUserPage : Page
    {        
        public EditUserPage(User user)
        {
            InitializeComponent();
            LoadRoles();
            txtUsername.Text = user.UserName;
            txtFullName.Text = user.FullName;
            txtEmail.Text = user.Email;
            txtPhone.Text = user.PhoneNumber;
            cmbRole.SelectedValue = user.RoleId;
        }

        private void LoadRoles()
        {
            var roles = DatabaseHelper.GetRoles();
            cmbRole.ItemsSource = roles;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            string username = txtUsername.Text.Trim();
            string fullName = txtFullName.Text.Trim();
            string email = txtEmail.Text.Trim();
            string phone = txtPhone.Text.Trim();
            string password = txtPassword.Password;
            string role;
            int roleId = -1;

            if (string.IsNullOrWhiteSpace(username) || username == "Enter username")
            {
                MessageBox.Show("Please enter a valid User Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUsername.Focus();
                return;
            }
            // Validate Full Name (alphabets + spaces)
            if (string.IsNullOrWhiteSpace(fullName) || fullName == "Enter full name")
            {
                MessageBox.Show("Please enter a valid Full Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }
            if (!Regex.IsMatch(fullName, @"^[A-Za-z ]+$"))
            {
                MessageBox.Show("Full Name must contain only alphabets and spaces.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validate Email
            if (string.IsNullOrWhiteSpace(email) || email == "Enter email")
            {
                MessageBox.Show("Please enter a valid Email Id.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }
            if (!Regex.IsMatch(email, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid Email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Validate Phone Number (10 digits)
            if (string.IsNullOrWhiteSpace(phone) || phone == "Enter phone number")
            {
                MessageBox.Show("Please enter a valid 10 digit Phone Number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtPhone.Focus();
                return;
            }
            if (!Regex.IsMatch(phone.ToString(), @"^[0-9]{10}$"))
            {
                MessageBox.Show("Phone Number must be 10 digits.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            if (cmbRole.SelectedValue != null)
            {
                roleId = (int)cmbRole.SelectedValue;
                role = (cmbRole.SelectedItem as Role)?.RoleName;
            }
            else
            {
                MessageBox.Show("Please select a role before proceeding.");
                return;
            }

            var user = new User
            {
                UserName = username,
                Password = password,
                FullName = fullName,
                PhoneNumber = phone,
                Email = email,
                RoleId = roleId,
                Role=role,
            };

            string result = DatabaseHelper.UpdateUser(user);
            if (result == "Success")
                MessageBox.Show("User updated successfully!");
            else
                MessageBox.Show("Error: " + result);
        }
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            ClearForm();
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }
        private void ClearForm()
        {
            txtUsername.Clear();
            txtFullName.Clear();
            txtEmail.Clear();
            txtPhone.Clear();
            txtPassword.Clear();
            cmbRole.SelectedIndex = -1;
        }
    }
}