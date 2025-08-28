using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using Kiosk_Application.Data;
using Kiosk_Application.Model;

namespace Kiosk_Application.Pages
{
    public partial class GuestHouseEntryPage : Page
    {
        public GuestHouseEntryPage()
        {
            InitializeComponent();
            txtName_LostFocus(null, null);
            txtType_LostFocus(null, null);
            txtBeds_LostFocus(null, null);
            txtBalconies_LostFocus(null, null);
            txtSinceYear_LostFocus(null, null);
            txtDescription_LostFocus(null, null);
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                var guestHouse = new GuestHouse
                {
                    Name = txtName.Text,
                    Type = txtType.Text,
                    Beds = int.TryParse(txtBeds.Text, out int beds) ? beds : 0,
                    Balconies = int.TryParse(txtBalconies.Text, out int balconies) ? balconies : 0,
                    IsGatedCommunity = chkGatedCommunity.IsChecked ?? false,
                    SinceYear = int.TryParse(txtSinceYear.Text, out int year) ? year : (int?)null,
                    Description = txtDescription.Text,
                    AvailableFrom = dpAvailableFrom.SelectedDate,
                    Status = (cmbStatus.SelectedItem as ComboBoxItem)?.Content?.ToString() ?? "Vacant",
                    ImageUrl = txtImageUrl.Text
                };

                DatabaseHelper.InsertGuestHouse(guestHouse);

                MessageBox.Show("Guest House saved successfully!", "Success",
                                MessageBoxButton.OK, MessageBoxImage.Information);

                // Optionally clear form
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error: {ex.Message}", "Error",
                                MessageBoxButton.OK, MessageBoxImage.Error);
            }
        }

        private void ClearForm()
        {
            txtName.Clear();
            txtType.Clear();
            txtBeds.Clear();
            txtBalconies.Clear();
            chkGatedCommunity.IsChecked = false;
            txtSinceYear.Clear();
            txtDescription.Clear();
            txtImageUrl.Clear();
            dpAvailableFrom.SelectedDate = null;
            cmbStatus.SelectedIndex = 0;
            txtName_LostFocus(null, null);
            txtType_LostFocus(null, null);
            txtBeds_LostFocus(null, null);
            txtBalconies_LostFocus(null, null);
            txtSinceYear_LostFocus(null, null);
            txtDescription_LostFocus(null, null);
        }


        private void txtName_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtName.Text == "Enter Guest House Name")
            {
                txtName.Text = "";
                txtName.Foreground = Brushes.Black;
            }
        }

        private void txtName_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                txtName.Text = "Enter Guest House Name";
                txtName.Foreground = Brushes.Gray;
            }
        }

        private void txtType_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtType.Text == "Enter Type (e.g. 2 BHK Villa)")
            {
                txtType.Text = "";
                txtType.Foreground = Brushes.Black;
            }
        }

        private void txtType_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtType.Text))
            {
                txtType.Text = "Enter Type (e.g. 2 BHK Villa)";
                txtType.Foreground = Brushes.Gray;
            }
        }

        private void txtBeds_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBeds.Text == "Beds")
            {
                txtBeds.Text = "";
                txtBeds.Foreground = Brushes.Black;
            }
        }

        private void txtBeds_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBeds.Text))
            {
                txtBeds.Text = "Beds";
                txtBeds.Foreground = Brushes.Gray;
            }
        }

        private void txtBalconies_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtBalconies.Text == "Balconies")
            {
                txtBalconies.Text = "";
                txtBalconies.Foreground = Brushes.Black;
            }
        }

        private void txtBalconies_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtBalconies.Text))
            {
                txtBalconies.Text = "Balconies";
                txtBalconies.Foreground = Brushes.Gray;
            }
        }

        private void txtSinceYear_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtSinceYear.Text == "Since Year (e.g. 2010)")
            {
                txtSinceYear.Text = "";
                txtSinceYear.Foreground = Brushes.Black;
            }
        }

        private void txtSinceYear_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSinceYear.Text))
            {
                txtSinceYear.Text = "Since Year (e.g. 2010)";
                txtSinceYear.Foreground = Brushes.Gray;
            }
        }

        private void txtDescription_GotFocus(object sender, RoutedEventArgs e)
        {
            if (txtDescription.Text == "Enter Description...")
            {
                txtDescription.Text = "";
                txtDescription.Foreground = Brushes.Black;
            }
        }

        private void txtDescription_LostFocus(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtDescription.Text))
            {
                txtDescription.Text = "Enter Description...";
                txtDescription.Foreground = Brushes.Gray;
            }
        }
    
    }
}