using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Navigation;
using Kiosk_Application.Data;
using Kiosk_Application.Model;

namespace Kiosk_Application.Pages
{
    public partial class PermanantAccommodationPage : Page
    {
        private GuestHouse _guestHouse;
        private string Rank;
        private string Area;
        List<GuestHouse> houses;
        public PermanantAccommodationPage(GuestHouse guestHouse, string rank)
        {
            InitializeComponent();
            _guestHouse = guestHouse;
            Rank = rank;
            LoadAccommodationTypes();
        }

        private void LoadAccommodationTypes()
        {
            houses = DatabaseHelper.GetGuestHouses(Rank, Area);
            foreach (var type in houses)
            {
                Border border = new Border
                {
                    BorderBrush = type.Status == "Vacant" ? Brushes.Green : type.Status == "Selected" ? Brushes.DarkRed : Brushes.LightGray,
                    BorderThickness = new Thickness(1.5),
                    CornerRadius = new CornerRadius(10),
                    Background = new SolidColorBrush(Color.FromRgb(255, 240, 240)),
                    Margin = new Thickness(10),
                    Width = 200,
                    Height = 100
                };

                Button button = new Button
                {
                    Content = new StackPanel
                    {
                        Children =
                        {
                            new TextBlock
                            {
                                Text = type.QuarterNo,
                                FontSize = 18,
                                FontWeight = FontWeights.Bold,
                                Foreground = Brushes.Red,
                                HorizontalAlignment = HorizontalAlignment.Center
                            },
                            new TextBlock
                            {
                                Text = "Quarter :"+type.Type,
                                FontSize = 14,
                                Foreground = Brushes.Black,
                                HorizontalAlignment = HorizontalAlignment.Center
                            },
                            new TextBlock
                            {
                                Text = "Status :"+type.Status,
                                FontSize = 14,
                                Foreground = Brushes.Black,
                                HorizontalAlignment = HorizontalAlignment.Center
                            }
                        }
                    },
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Tag = type.Id
                };

                button.Click += Type_Click;

                border.Child = button;
                TypeItemsPanel.Items.Add(border);
            }
        }

        private void Type_Click(object sender, RoutedEventArgs e)
        {
            if (sender is Button btn)
            {
                string selectedType = btn.Tag.ToString();
                //MessageBox.Show($"You selected: {selectedType}", "Accommodation Type");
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