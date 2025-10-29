using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using Kiosk_Application.Data;
using Kiosk_Application.Model;

namespace Kiosk_Application
{
    public partial class ManageReservationsPage : Page
    {
        private List<Reservation> reservations;

        public ManageReservationsPage()
        {
            InitializeComponent();
            LoadReservations();
        }

        private void LoadReservations()
        {           
            reservations = DatabaseHelper.GetAllReservation();
            dgReservations.ItemsSource = reservations;
        }

        private void btnApprove_Click(object sender, RoutedEventArgs e)
        {
            if (dgReservations.SelectedItem is Reservation selected)
            {
                selected.ReservationStatus = "Approved";
                dgReservations.Items.Refresh();
                DatabaseHelper.UpdateReservation(selected);
                MessageBox.Show($"Reservation ID {selected.Id} approved ✅", "Approved", MessageBoxButton.OK, MessageBoxImage.Information);
            }
            else
            {
                MessageBox.Show("Please select a reservation to approve.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnReject_Click(object sender, RoutedEventArgs e)
        {
            if (dgReservations.SelectedItem is Reservation selected)
            {
                selected.ReservationStatus = "Rejected";
                dgReservations.Items.Refresh();
                DatabaseHelper.UpdateReservation(selected);
                MessageBox.Show($"Reservation ID {selected.Id} rejected ❌", "Rejected", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
            else
            {
                MessageBox.Show("Please select a reservation to reject.", "Error", MessageBoxButton.OK, MessageBoxImage.Warning);
            }
        }

        private void btnRefresh_Click(object sender, RoutedEventArgs e)
        {
            LoadReservations();
        }
    }
}