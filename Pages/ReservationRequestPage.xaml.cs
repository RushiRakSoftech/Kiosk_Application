using System.Windows;
using System.Windows.Controls;
using Kiosk_Application.Model;

namespace Kiosk_Application.Pages
{
    public partial class ReservationRequestPage : Page
    {
        //private GuestHouse _guestHouse;

        public ReservationRequestPage()
        {
            InitializeComponent();
           // _guestHouse = guestHouse;
            //LoadReservationInfo();
        }

        private void LoadReservationInfo()
        {
          // txtHouseTitle.Text = $"For {_guestHouse.Name} | {_guestHouse.Type}";
           // txtAvailable.Text = $"Available From Date: {_guestHouse.AvailableFrom}";
        }

        private void SendRequest_Click(object sender, RoutedEventArgs e)
        {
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

            // Save or send request (API/database logic can be added here)
            //MessageBox.Show($"Reservation request sent for {fullName} \n" +
             //               $"Guest House: {_guestHouse.Name}\n" +
            //                $"Check-In: {checkIn:dd-MMM-yyyy}\nCheck-Out: {checkOut:dd-MMM-yyyy}",
             //               "Success", MessageBoxButton.OK, MessageBoxImage.Information);

            // Navigate back after request
            NavigationService?.GoBack();
        }

        private void Close_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }
    }
}