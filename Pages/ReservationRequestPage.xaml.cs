using System;
using System.Windows;
using System.Windows.Controls;
using System.Text.RegularExpressions;
using System.Windows.Media;
using Kiosk_Application.Data;
using Kiosk_Application.Model;

namespace Kiosk_Application.Pages
{
    public partial class ReservationRequestPage : Page
    {
        private GuestHouse _guestHouse;

        public ReservationRequestPage(GuestHouse guestHouse)
        {
            InitializeComponent();
            _guestHouse = guestHouse;
            dpCheckIn.SelectedDate = DateTime.Today;
            dpCheckIn.DisplayDateStart = DateTime.Today;
            dpCheckOut.SelectedDate = DateTime.Today;
            dpCheckOut.DisplayDateStart = DateTime.Today;
            LoadReservationInfo();
        }
        private void LoadReservationInfo()
        {
           txtHouseTitle.Text = $"For {_guestHouse.Name} | {_guestHouse.Type}";
           txtAvailable.Text = $"Available From Date: " + (_guestHouse.Status == "Occupied" ? "Not Available" : Convert.ToDateTime(_guestHouse.AvailableFrom).ToString("dd/MM/yyyy"));
           //$"Available From Date: {Convert.ToDateTime(_guestHouse.AvailableFrom).ToString("dd/MM/yyyy")}";
        }

        private void txtFullName_GotFocus(object sender, RoutedEventArgs e)
        {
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

        private void txtRank_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtRank.Text == "Enter Rank")
            {
                txtRank.Text = "";
                txtRank.Foreground = Brushes.Black;
            }
        }

        private void txtRank_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtRank.Text))
            {
                txtRank.Text = "Enter Rank";
                txtRank.Foreground = Brushes.Gray;
            }
        }

        private void txtMobile_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtMobile.Text == "Enter Mobile Number")
            {
                txtMobile.Text = "";
                txtMobile.Foreground = Brushes.Black;
            }
        }

        private void txtMobile_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMobile.Text))
            {
                txtMobile.Text = "Enter Mobile Number";
                txtMobile.Foreground = Brushes.Gray;
            }
        }

        private void txtEmail_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtEmail.Text == "Enter Email Id")
            {
                txtEmail.Text = "";
                txtEmail.Foreground = Brushes.Black;
            }
        }

        private void txtEmail_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtEmail.Text))
            {
                txtEmail.Text = "Enter Email Id";
                txtEmail.Foreground = Brushes.Gray;
            }
        }

        private void SendRequest_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtFullName.Text) || txtFullName.Text == "Enter Full Name")
            {
                MessageBox.Show("Please enter a valid Full Name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtFullName.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtRank.Text) || txtRank.Text == "Enter Rank")
            {
                MessageBox.Show("Please enter a valid Rank.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtRank.Focus();
                return;
            }
            if (string.IsNullOrWhiteSpace(txtMobile.Text) || txtMobile.Text == "Enter Mobile Number")
            {
                MessageBox.Show("Please enter a valid Mobile Number.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtMobile.Focus();
                return;
            }
            // Validate Phone Number (10 digits)
            if (!Regex.IsMatch(txtMobile.Text, @"^[0-9]{10}$"))
            {
                MessageBox.Show("Phone Number must be 10 digits.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(txtEmail.Text) || txtEmail.Text == "Enter Email Id")
            {
                MessageBox.Show("Please enter a valid Email ID.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                txtEmail.Focus();
                return;
            }
            // Validate Email
            if (!Regex.IsMatch(txtEmail.Text, @"^[^@\s]+@[^@\s]+\.[^@\s]+$"))
            {
                MessageBox.Show("Invalid Email address.", "Validation Error", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            // Collect details
            var fullName = txtFullName.Text;
            var rank = txtRank.Text;
            var mobile = txtMobile.Text;
            var email = txtEmail.Text;
            var checkIn = dpCheckIn.SelectedDate;
            var checkOut = dpCheckOut.SelectedDate;

            // Basic validation
            if (string.IsNullOrWhiteSpace(fullName) || checkIn == null || checkOut == null)
            {
                MessageBox.Show("Please fill all required fields.", "Validation Error",
                                MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

              var reservation = new Reservation
              {
                  Id = _guestHouse.Id,
                  GuestHouseName = _guestHouse.Name,
                  FullName = txtFullName.Text,
                  Rank = txtRank.Text,
                  Mobile = txtMobile.Text,
                  Email = txtEmail.Text,
                  CheckIn = dpCheckIn.SelectedDate,
                  CheckOut = dpCheckOut.SelectedDate,
                  ReservationStatus="Pending",                  
                };
            object count = (object)DatabaseHelper.UseExecuteScaler("SELECT COUNT(*) FROM Reservations WHERE GuestHouseName = '"+_guestHouse.Name+"' AND ReservationStatus='Approved'");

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
                           $"Guest House: {_guestHouse.Name}\n" +
                            $"Check-In: {checkIn:dd-MMM-yyyy}\nCheck-Out: {checkOut:dd-MMM-yyyy}",
                           "Success", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            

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