using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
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
using Kiosk_Application.Model;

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
        }

        private void LoadGuestHouses()
        {
            var houses = DatabaseHelper.GetGuestHouses();
        }

        private void TempGuestHouse_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string guestHouseName)
            {
                // Navigate to details page and pass Guest House name
                var houses = DatabaseHelper.GetGuestHouses();
                var firstHouse = houses[0];
                NavigationService.Navigate(new AccommodationDetails(firstHouse));
            }
        }

         private void PermGuestHouse_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button button && button.Tag is string guestHouseName)
            {
                // Navigate to details page and pass Guest House name
                  var houses = DatabaseHelper.GetGuestHouses();
                var firstHouse = houses[0];
                NavigationService.Navigate(new PermanantAccommodationPage());
            }
        }
    }
}
