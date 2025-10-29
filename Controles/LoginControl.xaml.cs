using Kiosk_Application.Data;
using Kiosk_Application.Helpers;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Kiosk_Application
{
    /// <summary>
    /// Interaction logic for LoginControl.xaml
    /// </summary>
    public partial class LoginControl : UserControl
    {
        private static KeyBoardHelper _keyboardhelper = new KeyBoardHelper();

        public LoginControl()
        {
            InitializeComponent();
            _keyboardhelper.CloseTouchKeyboard();
            //txtUserName.Text = "Admin";
            //passwordBox.Password = "Admin";

            string exePath = AppDomain.CurrentDomain.BaseDirectory;

            string imagePath_Key = System.IO.Path.Combine(exePath, "images", "key.jpg");

            imgKey.Source = new BitmapImage(new Uri(imagePath_Key, UriKind.Absolute));
        }

        private void Cleare_Click(object sender, RoutedEventArgs e)
        {
            _keyboardhelper.CloseTouchKeyboard();
            txtUserName.Text = "";
            passwordBox.Password = "";
        }


        private void Login_Click(object sender, RoutedEventArgs e)
        {
            _keyboardhelper.CloseTouchKeyboard();
            if (String.IsNullOrEmpty(txtUserName.Text))
            {
                MessageBox.Show("Please provide the User Name.", "Warning!!!");
                txtUserName.Focus();
                return;
            }
            else if (String.IsNullOrEmpty(passwordBox.Password))
            {
                MessageBox.Show("Please provide the Password.", "Warning!!!");
                passwordBox.Focus();
                return;
            }
            else if (DatabaseHelper.AuthenticateUser(txtUserName.Text, passwordBox.Password))
            {
                // Hide or disable login layer
                UserManagementPage userWindow = new UserManagementPage();
                userWindow.Owner = Application.Current.MainWindow;
                txtUserName.Text = "";
                passwordBox.Password = "";
                userWindow.ShowDialog();

            }
            else
            {
                LoginLayer.Visibility = Visibility.Visible;
                passwordBox.Password = "";
                txtUserName.Text = "";
                txtUserName.Focus();
                MessageBox.Show("Login failed! Please provide some valid credentials.", "Warning!!!");
            }

        }
        private void userNameBox_GotFocus(object sender, RoutedEventArgs e)
        {
            //_keyboardhelper.CloseTouchKeyboard();
            _keyboardhelper.ShowTouchKeyboard();
        }

        private void passwordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            //_keyboardhelper.CloseTouchKeyboard();
            _keyboardhelper.ShowTouchKeyboard();
        }

    }
}
