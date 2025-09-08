using System;
using System.Collections.Generic;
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
using Kiosk_Application.Data;

namespace Kiosk_Application
{
    /// <summary>
    /// Interaction logic for LoginControl.xaml
    /// </summary>
    public partial class LoginControl : UserControl
    {
        public LoginControl()
        {
            InitializeComponent();    
            //txtUserName.Text = "Admin";
            //passwordBox.Password = "Admin";        
        }

        private void Cleare_Click(object sender, RoutedEventArgs e)
        {
            txtUserName.Text = "";
            passwordBox.Password = "";
        }
        

        private void Login_Click(object sender, RoutedEventArgs e)
        {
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
    }
}
