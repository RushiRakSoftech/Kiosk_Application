using Kiosk_Application.Data;
using Kiosk_Application.Helpers;
using Kiosk_Application.Model;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kiosk_Application.Pages
{
    public partial class ReservationRequestPage : Page
    {
        private static KeyBoardHelper _keyBoardHelper = new KeyBoardHelper();

        private GuestHouse _guestHouse;

        private List<String> ranks;
        public ReservationRequestPage(GuestHouse guestHouse)
        {
            InitializeComponent();
            _keyBoardHelper.CloseTouchKeyboard();
            _guestHouse = guestHouse;
            //dpCheckIn.SelectedDate = DateTime.Today;
            //dpCheckIn.DisplayDateStart = DateTime.Today;
            //dpCheckOut.SelectedDate = DateTime.Today;
            //dpCheckOut.DisplayDateStart = DateTime.Today;
            LoadReservationInfo();
        }
        private void LoadReservationInfo()
        {
            txtHouseTitle.Text = $"For {_guestHouse.QuarterNo} | {_guestHouse.Type}";
            //txtAvailable.Text = $"Available From Date: " + (_guestHouse.Status == "Occupied" ? "Not Available" : Convert.ToDateTime(_guestHouse.AvailableFrom).ToString("dd/MM/yyyy"));
            //$"Available From Date: {Convert.ToDateTime(_guestHouse.AvailableFrom).ToString("dd/MM/yyyy")}";
            ranks = DatabaseHelper.getAllRanksByType(_guestHouse.RankType);
            cmbRanks.ItemsSource = ranks;
        }

        private void txtFullName_GotFocus(object sender, RoutedEventArgs e)
        {
            //_keyBoardHelper.CloseTouchKeyboard();
            _keyBoardHelper.ShowTouchKeyboard();
            if (txtFullName.Text == "Enter Full Name")
            {
                txtFullName.Text = "";
                txtFullName.Foreground = Brushes.Black;
            }
        }

        private void txtFullName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                txtFullName.Text = "Enter Full Name";
                txtFullName.Foreground = Brushes.Gray;
            }
        }

        private void txtMobile_GotFocus(object sender, RoutedEventArgs e)
        {
            //_keyBoardHelper.CloseTouchKeyboard();
            _keyBoardHelper.ShowTouchKeyboard();
            if (txtUnit.Text == "Enter Unit")
            {
                txtUnit.Text = "";
                txtUnit.Foreground = Brushes.Black;
            }
        }

        private void txtMobile_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUnit.Text))
            {
                txtUnit.Text = "Enter Unit";
                txtUnit.Foreground = Brushes.Gray;
            }
        }

        //private void txtEmail_GotFocus(object sender, RoutedEventArgs e)
        //{
        //    //_keyBoardHelper.CloseTouchKeyboard();
        //    _keyBoardHelper.ShowTouchKeyboard();
        //    if (txtEmail.Text == "Enter Email Id")
        //    {
        //        txtEmail.Text = "";
        //        txtEmail.Foreground = Brushes.Black;
        //    }
        //}

        //private void txtEmail_LostFocus(object sender, RoutedEventArgs e)
        //{
        //    if (string.IsNullOrWhiteSpace(txtEmail.Text))
        //    {
        //        txtEmail.Text = "Enter Email Id";
        //        txtEmail.Foreground = Brushes.Gray;
        //    }
        //}

        private void SendRequest_Click(object sender, RoutedEventArgs e)
        {
            _keyBoardHelper.CloseTouchKeyboard();
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || txtFullName.Text == "Enter Full Name")
            {
                MessageBox.Show("Please enter a valid Full Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }
            //if (cmbRanks?.SelectedItem != null)
            //{
            //    MessageBox.Show("Please enter a valid Rank.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            //    cmbRanks    .Focus();
            //    return;
            //}
            if (string.IsNullOrWhiteSpace(txtUnit.Text) || txtUnit.Text == "Enter Mobile Number")
            {
                MessageBox.Show("Please enter your Unit.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtUnit.Focus();
                return;
            }
            // Validate Phone Number (10 digits)
            //if (!Regex.IsMatch(txtUnit.Text, @"^[0-9]{10}$"))
            //{
            //    MessageBox.Show("Phone Number must be 10 digits.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            //    return;
            //}
            //if (string.IsNullOrWhiteSpace(txtEmail.Text) || txtEmail.Text == "Enter Email Id")
            //{
            //    MessageBox.Show("Please enter a valid Email ID.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
            //    txtEmail.Focus();
            //    return;
            //}
            // Validate Email
            //if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            //{
            //    MessageBox.Show("Invalid Email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            //    return;
            //}

            // Collect details
            var fullName = txtFullName.Text;
            //var rank = (cmbRanks.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Rank";
            var mobile = txtUnit.Text;
            //var email = txtEmail.Text;
            //var checkIn = dpCheckIn.SelectedDate;
            //var checkOut = dpCheckOut.SelectedDate;

            // Basic validation
            //if (string.IsNullOrWhiteSpace(fullName) || checkIn == null || checkOut == null)
            //{
            //    MessageBox.Show("Please fill all required fields.", "Validation Error",
            //                    MessageBoxButton.OK, MessageBoxImage.Warning);
            //    return;
            //}

            string selectedRank = cmbRanks.SelectedItem as string ?? string.Empty;

            var reservation = new Reservation
            {
                Id = _guestHouse.Id,
                GuestHouseName = _guestHouse.QuarterNo,
                FullName = txtFullName.Text,
                Unit = txtUnit.Text,
                Rank =selectedRank,
                //Mobile = txtUnit.Text,
                //Email = txtEmail.Text,
                //CheckIn = dpCheckIn.SelectedDate,
                //CheckOut = dpCheckOut.SelectedDate,
                ReservationStatus = "Pending",
            };
            object count = (object)DatabaseHelper.UseExecuteScaler("SELECT COUNT(*) FROM Reservations WHERE GuestHouseName = '" + _guestHouse.QuarterNo + "' AND ReservationStatus='Approved'");

            if (Convert.ToInt16(count) > 0)
            {
                MessageBox.Show("Guest house not available!", "Validation Error",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            else
            {
                DatabaseHelper.InsertReservation(reservation);
                // Save or send request (API/database logic can be added here)
                MessageBox.Show($"Reservation request sent for {fullName} \n" +
                           $"Guest House: {_guestHouse.QuarterNo}\n",
                           "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }

            //$"Check-In: {checkIn:dd-MMM-yyyy}\nCheck-Out: {checkOut:dd-MMM-yyyy}"

            // Navigate back after request
            NavigationService?.GoBack();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

    }
}