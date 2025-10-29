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
using Kiosk_Application.Pages;
using Kiosk_Application.Admin;

namespace Kiosk_Application
{
    public partial class UserManagementPage : Window
    {
        public UserManagementPage()
        {
            InitializeComponent();
        }

        private void CreateUser_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new UserCreationPage());
        }

        private void ManageUsers_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new ManageUsersPage());
        }

        private void Roles_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new RolesPage());
        }

        private void Ranks_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new RankPage());
        }

        private void Reservation_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new ManageReservationsPage());
        }

        private void Permissions_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new PermissionsPage());
        }
        
        private void GuestHouse_Click(object sender, RoutedEventArgs e)
        {
             ContentFrame.Navigate(new GuestHouseEntryPage());
        }
        private void Areas_Click(object sender, RoutedEventArgs e)
        {
            ContentFrame.Navigate(new Areas());
        }

    }
}