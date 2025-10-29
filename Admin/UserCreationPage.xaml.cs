using System;
using System.Windows;
using System.Text.RegularExpressions;
using System.Windows.Controls;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;
using System.Windows.Media;
using System.Security.Cryptography;
using System.Text;
using Kiosk_Application.Model;
using Kiosk_Application.Data;
using Kiosk_Application.Helpers;

namespace Kiosk_Application
{
    public partial class UserCreationPage : Page
    {
        private static KeyBoardHelper _keyBoardHelper = new KeyBoardHelper();

        List<Role> roles;
        public UserCreationPage()
        {
            InitializeComponent();
            LoadRoles();
            _keyBoardHelper.CloseTouchKeyboard();
        }

        private void LoadRoles()
        {
            roles =  DatabaseHelper.GetRoles();
            cmbRole.ItemsSource = roles;
        }

        private void Save_Click(object sender, RoutedEventArgs e)
        {
            _keyBoardHelper.CloseTouchKeyboard();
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

            string result = DatabaseHelper.CreateUser(user);
            if (result == "Success")
            {
                MessageBox.Show("User created successfully!");
                ClearForm();
            }
               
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
            txtUsername_LostFocus(null, null);
            txtFullName_LostFocus(null, null);
            txtEmail_LostFocus(null, null);
            txtPhone_LostFocus(null, null);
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
        private void txtUsername_GotFocus(object sender, RoutedEventArgs e)
        {
            _keyBoardHelper.ShowTouchKeyboard();
            if (txtUsername.Text == "Enter username")
            {
                txtUsername.Text = "";
                txtUsername.Foreground = Brushes.Black;
            }
        }
        private void txtUsername_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text))
            {
                txtUsername.Text = "Enter username";
                txtUsername.Foreground = Brushes.Gray;
            }
        }
        private void txtFullName_GotFocus(object sender, RoutedEventArgs e)
        {
            _keyBoardHelper.ShowTouchKeyboard();
            if (txtFullName.Text == "Enter full name")
            {
                txtFullName.Text = "";
                txtFullName.Foreground = Brushes.Black;
            }
        }
        private void txtFullName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                txtFullName.Text = "Enter full name";
                txtFullName.Foreground = Brushes.Gray;
            }
        }
        private void txtEmail_GotFocus(object sender, RoutedEventArgs e)
        {
            _keyBoardHelper.ShowTouchKeyboard();
            if (txtEmail.Text == "Enter email")
            {
                txtEmail.Text = "";
                txtEmail.Foreground = Brushes.Black;
            }
        }
        private void txtEmail_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtEmail.Text = "Enter email";
                txtEmail.Foreground = Brushes.Gray;
            }
        }
        private void txtPhone_GotFocus(object sender, RoutedEventArgs e)
        {
            _keyBoardHelper.ShowTouchKeyboard();
            if (txtPhone.Text == "Enter phone number")
            {
                txtPhone.Text = "";
                txtPhone.Foreground = Brushes.Black;
            }
        }
        private void txtPhone_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtPhone.Text))
            {
                txtPhone.Text = "Enter phone number";
                txtPhone.Foreground = Brushes.Gray;
            }
        }

        private void passwordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            _keyBoardHelper.ShowTouchKeyboard();
        }

    }
    
}