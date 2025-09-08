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
    public partial class AccommodationDetails : Page
    {      
        private GuestHouse _guestHouse;
        List<GuestHouse> houses;
        public AccommodationDetails(GuestHouse guestHouse)
        {
            InitializeComponent();          
            _guestHouse = guestHouse;
            //LoadDynamicGuestHouse();
            LoadGuestHouses();
        }

        private void LoadGuestHouses()
        {
            houses = DatabaseHelper.GetGuestHouses(_guestHouse.GuestType);

            // Clear existing items
            GuestHouseContainer.Children.Clear();

            foreach (var house in houses)
            {
                // Border
                Border border = new Border
                {
                    BorderBrush = house.Status == "Vacant" ? Brushes.Green : house.Status == "Selected" ? Brushes.DarkRed : Brushes.LightGray,
                    BorderThickness = new Thickness(2),
                    CornerRadius = new CornerRadius(8),
                    Margin = new Thickness(5),
                    Background = Brushes.White,
                    Width = 200,
                    Height = 180
                };

                // Button
                Button button = new Button
                {
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Tag = house.Id // store GuestHouseId for navigation
                };
                button.Click += GuestHouse_Click;

                // StackPanel
                StackPanel panel = new StackPanel();

                // Image
                Image img = new Image
                {
                    Height = 120,
                    Stretch = Stretch.UniformToFill,
                    ClipToBounds = true
                };

                // if image path is valid
                if (!string.IsNullOrEmpty(house.Images[0]))
                {
                    try
                    {
                        img.Source = new BitmapImage(new Uri(house.Images[0], UriKind.RelativeOrAbsolute));
                    }
                    catch
                    {
                        // fallback image
                        img.Source = new BitmapImage(new Uri("pack://application:,,,/Images/default.png"));
                    }
                }

                // TextBlock (Name)
                TextBlock txt = new TextBlock
                {
                    Text = house.Name,
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Margin = new Thickness(5),
                    FontWeight = FontWeights.Bold
                };

                // TextBlock (Type / Status)
                TextBlock txt2 = new TextBlock
                {
                    Text = $"{house.Type} - {house.Status}",
                    HorizontalAlignment = HorizontalAlignment.Center,
                    Foreground = Brushes.Gray,
                    FontSize = 12
                };

                // Add children
                panel.Children.Add(img);
                panel.Children.Add(txt);
                panel.Children.Add(txt2);

                button.Content = panel;
                border.Child = button;

                GuestHouseContainer.Children.Add(border);
            }
        }

        // Click Event Handler
        private void GuestHouse_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            { 
                var house = houses.FirstOrDefault(h => h.Id == Convert.ToInt16(btn.Tag.ToString()));            
                NavigationService.Navigate(new GuestHouseDetailsPage(house));
            }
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
