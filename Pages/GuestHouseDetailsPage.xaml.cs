using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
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
            txtTitle.Text = $"{_guestHouse.QuarterNo} | {_guestHouse.Type}";

            // Images (2x2 gallery)
            Image[] imageControls = { img1, img2, img3, img4 };
            for (int i = 0; i < _guestHouse.Images.Length && i < imageControls.Length; i++)
            {
                imageControls[i].Source = new BitmapImage(new Uri(_guestHouse.Images[i], UriKind.RelativeOrAbsolute));
            }
            //img1.Source = new BitmapImage(new Uri(_guestHouse.Images[0], UriKind.Relative));        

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
            //txtAvailable.Text = $"Available From Date: " + (_guestHouse.Status == "Occupied" ? "Not Available" : Convert.ToDateTime(_guestHouse.AvailableFrom).ToString("dd/MM/yyyy"));

            // Description
            txtDescription.Text = _guestHouse.Description;            
        }

        private void GuestHouse_Click(object sender, RoutedEventArgs e)
        {
            //if (sender is Button button && button.Tag is string guestHouseName)
            //{
            // Navigate to details page and pass Guest House name
            NavigationService.Navigate(new ReservationRequestPage(_guestHouse));
            //}
        }
        
        private void BackButton_Click(object sender, RoutedEventArgs e)
        {
            if (NavigationService != null && NavigationService.CanGoBack)
            {
                NavigationService.GoBack();
            }
        }

    }
}