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
using Kiosk_Application.Model;

namespace Kiosk_Application.Pages
{
    public partial class GuestHouseDetailsPage : Page
    {
        private GuestHouse _guestHouse;

        public GuestHouseDetailsPage(GuestHouse guestHouse)
        {
            InitializeComponent();
             _guestHouse = guestHouse;
            LoadDetails();
        }

        private void LoadDetails()
        {
            // Title
            txtTitle.Text = $"{_guestHouse.Name} | {_guestHouse.Type}";

            // Images (2x2 gallery)
             //img1.Source = new BitmapImage(new Uri(_guestHouse.Images[0], UriKind.Relative));
             //img2.Source = new BitmapImage(new Uri(_guestHouse.Images[1], UriKind.Relative));
             //img3.Source = new BitmapImage(new Uri(_guestHouse.Images[2], UriKind.Relative));
             //img4.Source = new BitmapImage(new Uri(_guestHouse.Images[3], UriKind.Relative));

            // Amenities
            amenitiesPanel.Children.Clear();
            foreach (var amenity in _guestHouse.Amenities)
            {
               var border = new Border
               {
                   Background = System.Windows.Media.Brushes.MistyRose,
                   Padding = new System.Windows.Thickness(10, 5, 10, 5),
                   CornerRadius = new System.Windows.CornerRadius(5),
                  Margin = new System.Windows.Thickness(5)
              };
             border.Child = new TextBlock
              {
                  Text = amenity,
                  FontSize = 14
              };
            amenitiesPanel.Children.Add(border);
            }

            // Available Date
            txtAvailable.Text = $"Available From Date: {_guestHouse.AvailableFrom}";

            // Description
             txtDescription.Text = _guestHouse.Description;
        }

        private void GuestHouse_Click(object sender, RoutedEventArgs e)
        {
            //if (sender is Button button && button.Tag is string guestHouseName)
            //{
            // Navigate to details page and pass Guest House name
            NavigationService.Navigate(new ReservationRequestPage());
            //}
        }
        
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            NavigationService?.GoBack();
        }

    }
}