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
        private string Rank;
        private string Area;
        List<GuestHouse> houses;
        public AccommodationDetails(GuestHouse guestHouse, string rank, string area)
        {
            InitializeComponent();
            _guestHouse = guestHouse;
            Rank = rank;
            Area = area;
            //LoadDynamicGuestHouse();
            LoadGuestHouses();
        }

        private void LoadGuestHouses()
        {
            houses = DatabaseHelper.GetGuestHouses(Rank, Area);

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
                    Width = 210,
                    Height = 80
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
                //Image img = new Image
                //{
                //    Height = 120,
                //    Stretch = Stretch.UniformToFill,
                //    ClipToBounds = true
                //};

                // if image path is valid
                //if (!string.IsNullOrEmpty(house.Images[0]))
                //{
                //    try
                //    {
                //        img.Source = new BitmapImage(new Uri(house.Images[0], UriKind.RelativeOrAbsolute));
                //    }
                //    catch
                //    {
                //        // fallback image
                //        img.Source = new BitmapImage(new Uri("pack://application:,,,/Images/default.png"));
                //    }
                //}

                //TextBlock (quarter Number)
                TextBlock quarterNum = new TextBlock
                {
                    Text = "P601",
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(-30, 0, 0, 0),
                    FontWeight = FontWeights.Bold,
                    FontSize = 14
                };

                // TextBlock (Assigned Name)
                TextBlock txt = new TextBlock
                {
                    Text = "Lt.Col A K Abcdefghijk",
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(-30,0,0,0),
                    FontWeight = FontWeights.Bold,
                    FontSize = 13
                };

                // TextBlock (Area Name)
                TextBlock txt2 = new TextBlock
                {
                    Text = house.Area,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(-30, 0, 0, 0),
                    Foreground = Brushes.Gray,
                    FontSize = 12
                };

                // Add children
                //panel.Children.Add(img);
                panel.Children.Add(quarterNum);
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
