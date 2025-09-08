using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using Kiosk_Application.Data;

namespace Kiosk_Application.Pages
{
    /// <summary>
    /// Interaction logic for Accommodation.xaml
    /// </summary>
    public partial class Accommodation : Page
    {
        public Accommodation()
        {
            InitializeComponent(); 
            string exePath = AppDomain.CurrentDomain.BaseDirectory;
            string TempimagePath = System.IO.Path.Combine(exePath, "images", "TempGuestHouse.png");
            string PermimagePath = System.IO.Path.Combine(exePath, "images", "PermGuestHouse.png");

            if (System.IO.File.Exists(TempimagePath))
            {
                TempImage.Source = new BitmapImage(new Uri(TempimagePath, UriKind.RelativeOrAbsolute));
                PermImage.Source = new BitmapImage(new Uri(PermimagePath, UriKind.RelativeOrAbsolute));
            }           
        }

        private void LoadGuestHouses()
        {
            var houses = DatabaseHelper.GetAllGuestHouses();
        }

        private void TempGuestHouse_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string guestHouseName)
            {
                // Navigate to details page and pass Guest House name
                var houses = DatabaseHelper.GetGuestHouses("Temporary");
                if (houses.Count > 0)
                {
                    var firstHouse = houses[0];
                    NavigationService.Navigate(new AccommodationDetails(firstHouse));
                }
                else
                {
                    MessageBox.Show("Please enter a Guesthouse details.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
                
            }
        }

         private void PermGuestHouse_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string guestHouseName)
            {
                // Navigate to details page and pass Guest House name
                var houses = DatabaseHelper.GetGuestHouses("Permanent");
                if (houses.Count > 0)
                {
                    var firstHouse = houses[0];
                    NavigationService.Navigate(new PermanantAccommodationPage(firstHouse));
                 }
                else
                {
                    MessageBox.Show("Please enter a Guesthouse details.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                }
            }
        }
    }
}
