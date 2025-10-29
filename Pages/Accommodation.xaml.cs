using Kiosk_Application.Admin;
using Kiosk_Application.Data;
using Kiosk_Application.Model;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;

namespace Kiosk_Application.Pages
{
    /// <summary>
    /// Interaction logic for Accommodation.xaml
    /// </summary>
    public partial class Accommodation : Page
    {
        List<GuestHouse> houses;

        public Accommodation()
        {
            InitializeComponent();
            //string exePath = AppDomain.CurrentDomain.BaseDirectory;
            //string TempimagePath = System.IO.Path.Combine(exePath, "images", "TempGuestHouse.png");
            //string PermimagePath = System.IO.Path.Combine(exePath, "images", "PermGuestHouse.png");
            //getAll(All, null);

            //if (System.IO.File.Exists(TempimagePath))
            //{
            //TempImage.Source = new BitmapImage(new Uri(TempimagePath, UriKind.RelativeOrAbsolute));
            //PermImage.Source = new BitmapImage(new Uri(PermimagePath, UriKind.RelativeOrAbsolute));
            //}

            //rankTypes = DatabaseHelper.getAllRankType();

            loadRanks();
            loadAreas();

            //areas = DatabaseHelper.getAllAreas();

            //cmbRanks.ItemsSource = rankTypes;
            //cmbAreas.ItemsSource = areas;
            //LoadRanks();
        }

        private void LoadGuestHouses(String status)
        {
            var selectedItemRank = cmbRanks.SelectedItem as ComboBoxItem;

            var selectedItemArea = cmbAreas.SelectedItem as ComboBoxItem;

            if (status == "Vacant")
            {
                houses = DatabaseHelper.getVacantGuestHouse();
            }
            else if (status == "Occupied")
            {
                houses = DatabaseHelper.getOccupiedGuestHouse();
            }
            else
            {
                houses = DatabaseHelper.GetAllGuestHouses();
            }

            if (selectedItemRank?.Tag != null)
            {
                string selectedRank = selectedItemRank.Tag.ToString();
                houses = houses.Where(h => h.RankType == selectedRank).ToList();
            }

            if (selectedItemArea?.Tag != null)
            {
                string selectedArea = selectedItemArea.Tag.ToString();
                houses = houses.Where(h => h.Area == selectedArea).ToList();
            }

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
                    Height = 100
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

                //TextBlock (quarter Number)
                TextBlock quarterNum = new TextBlock
                {
                    Text = house.QuarterNo,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(-30, 0, 0, 0),
                    FontWeight = FontWeights.Bold,
                    FontSize = 14
                };

                // TextBlock (Assigned Rank & Name)
                TextBlock RankAndName = new TextBlock
                {
                    Text = $"{house.Rank}  {house.Occupant}",
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(-30, 0, 0, 0),
                    FontWeight = FontWeights.Bold,
                    FontSize = 13
                };

                // TextBlock (Assigned Unit)
                TextBlock Unit = new TextBlock
                {
                    Text = house.Unit,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(-30, 0, 0, 0),
                    FontWeight = FontWeights.Bold,
                    FontSize = 13
                };

                // TextBlock (Area Name)
                TextBlock Area = new TextBlock
                {
                    Text = house.Area,
                    HorizontalAlignment = HorizontalAlignment.Left,
                    Margin = new Thickness(-30, 0, 0, 0),
                    Foreground = Brushes.Gray,
                    FontSize = 12
                };

                // Add children
                panel.Children.Add(quarterNum);
                panel.Children.Add(RankAndName);
                panel.Children.Add(Unit);
                panel.Children.Add(Area);

                button.Content = panel;
                border.Child = button;

                GuestHouseContainer.Children.Add(border);
            }
        }

        //private void LoadRanks()
        //{
        //    ranks = DatabaseHelper.GetRanks();
        //    cmbRanks.ItemsSource = ranks;
        //}

        //private void Select_Rank(object sender, SelectionChangedEventArgs e)
        //{
        //    if(cmbRanks.SelectedItem is ComboBoxItem selectedItem)
        //    {
        //        string rand = selectedItem.Content.ToString();
        //        cmbAreas.ItemsSource = DatabaseHelper.AreaFilter(rand);
        //    }
        //}

        //private void TempGuestHouse_Click(object sender, RoutedEventArgs e)
        //{
        //    if (sender is Button button && button.Tag is string guestHouseName)
        //    {
        //        var selectedRank = (cmbRanks.SelectedItem as ComboBoxItem)?.Content?.ToString();
        //        var selectedArea = cmbAreas.SelectedItem as string;

        //        // Navigate to details page and pass Guest House name
        //        var houses = DatabaseHelper.GetGuestHouses("Temporary", selectedRank, selectedArea);
                
        //        if (houses.Count > 0)
        //        {
        //            var firstHouse = houses[0];
        //            NavigationService.Navigate(new AccommodationDetails(firstHouse, selectedRank, selectedArea));
        //        }
        //        else
        //        {
        //            MessageBox.Show("Select Rank or Please enter a Guesthouse details.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
        //        }

        //    }
        //}

        //private void PermGuestHouse_Click(object sender, RoutedEventArgs e)
        //{
        //    if (sender is Button button && button.Tag is string guestHouseName)
        //    {
        //        var selectedRank = (cmbRanks.SelectedItem as Ranks)?.RankName;
        //        var selectedArea = (cmbAreas.SelectedItem as Area)?.AreaName;

        //        // Navigate to details page and pass Guest House name
        //        var houses = DatabaseHelper.GetGuestHouses("Permanent", selectedRank, selectedArea);
        //        if (houses.Count > 0)
        //        {
        //            var firstHouse = houses[0];
        //            NavigationService.Navigate(new PermanantAccommodationPage(firstHouse, (cmbRanks.SelectedItem as Ranks)?.RankName));
        //        }
        //        else
        //        {
        //            MessageBox.Show("Select Rank or Please enter a Guesthouse details.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
        //        }
        //    }
        //}

        private void cmbRanks_PreviewTouchUp(object sender, TouchEventArgs e)
        {
            var cmb = sender as ComboBox;
            if (cmb != null && !cmb.IsDropDownOpen)
            {
                cmb.IsDropDownOpen = true;
                e.Handled = true;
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

        private void getAll(object sender, RoutedEventArgs e)
        {
            All.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#D70E13"));
            All.Foreground = Brushes.White;

            Vacant.Background = Brushes.White;
            Vacant.Foreground = (SolidColorBrush)(new BrushConverter().ConvertFrom("#D70E13"));

            Occupied.Background = Brushes.White;
            Occupied.Foreground = (SolidColorBrush)(new BrushConverter().ConvertFrom("#D70E13"));

            LoadGuestHouses("All");
        }

        private void getVacant(object sender, RoutedEventArgs e)
        {
            Vacant.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#D70E13"));
            Vacant.Foreground = Brushes.White;

            All.Background = Brushes.White;
            All.Foreground = (SolidColorBrush)(new BrushConverter().ConvertFrom("#D70E13"));

            Occupied.Background = Brushes.White;
            Occupied.Foreground = (SolidColorBrush)(new BrushConverter().ConvertFrom("#D70E13"));

            LoadGuestHouses("Vacant");
        }

        private void getOccupied(object sender, RoutedEventArgs e)
        {
            Occupied.Background = (SolidColorBrush)(new BrushConverter().ConvertFrom("#D70E13"));
            Occupied.Foreground = Brushes.White;

            Vacant.Background = Brushes.White;
            Vacant.Foreground = (SolidColorBrush)(new BrushConverter().ConvertFrom("#D70E13"));

            All.Background = Brushes.White;
            All.Foreground = (SolidColorBrush)(new BrushConverter().ConvertFrom("#D70E13"));

            LoadGuestHouses("Occupied");
        }

        private void loadRanks()
        {
            cmbRanks.Items.Clear();

            cmbRanks.Items.Add(new ComboBoxItem
            {
                Content = "-- No Ranks --",
                Tag = null
            });

            HashSet<String> Types = DatabaseHelper.getAllRankType();

            foreach (String type in Types)
            {
                cmbRanks.Items.Add(new ComboBoxItem
                {
                    Content = type,
                    Tag = type
                });
            }
        }

        private void loadAreas()
        {
            cmbAreas.Items.Clear();

            cmbAreas.Items.Add(new ComboBoxItem
            {
                Content = "-- No Areas --",
                Tag = null
            });

            List<String> areas = DatabaseHelper.getAllAreas();

            foreach (String area in areas)
            {
                cmbAreas.Items.Add(new ComboBoxItem
                {
                    Content = area,
                    Tag = area
                });
            }
        }
    }
}
