using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.IO;
using System.Collections.Generic;
using Microsoft.Win32;
using Kiosk_Application.Data;
using Kiosk_Application.Model;


namespace Kiosk_Application.Pages
{
    public partial class GuestHouseEntryPage : Page
    {
        string savedImagePath = "";
        public GuestHouseEntryPage()
        {
            InitializeComponent();
            txtName_LostFocus(null, null);
            txtType_LostFocus(null, null);
            txtBeds_LostFocus(null, null);
            txtBalconies_LostFocus(null, null);
            txtSinceYear_LostFocus(null, null);
            txtDescription_LostFocus(null, null);
            rbTemporary.IsChecked = true;
            dpAvailableFrom.SelectedDate = DateTime.Today;
            dpAvailableFrom.DisplayDateStart = DateTime.Today;
        }

        private void btnSave_Click(object sender, RoutedEventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtName.Text) || txtName.Text == "Enter Guest House Name")
                {
                    MessageBox.Show("Please enter a valid guest house name.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtName.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtType.Text) || txtType.Text == "Enter Type (e.g. 2 BHK Villa)")
                {
                    MessageBox.Show("Please enter a valid guest house Type.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtType.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtDescription.Text) || txtDescription.Text == "Enter Description...")
                {
                    MessageBox.Show("Please enter a valid Description.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtDescription.Focus();
                    return;
                }
                if (string.IsNullOrWhiteSpace(txtImageUrl.Text) || txtImageUrl.Text == "Enter Description...")
                {
                    MessageBox.Show("Please enter a valid Images.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtImageUrl.Focus();
                    return;
                }
                string guestType = "";
                if (rbTemporary.IsChecked == true)
                    guestType = "Temporary";
                else if (rbPermanent.IsChecked == true)
                    guestType = "Permanent";
                if (string.IsNullOrWhiteSpace(txtSinceYear.Text) || txtSinceYear.Text == "Since Year (e.g. 2010)")
                {
                    MessageBox.Show("Please enter a valid SinceYear.", "Validation", MessageBoxButton.OK, MessageBoxImage.Warning);
                    txtSinceYear.Focus();
                    return;
                }

                if (string.IsNullOrEmpty(txtImageUrl.Text))
                {
                    MessageBox.Show("Please select an image first.");
                    return;
                }
                
                // Create Images folder if not exists
                string imagesFolder = System.IO.Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images");
                if (!Directory.Exists(imagesFolder))
                {
                    Directory.CreateDirectory(imagesFolder);
                }

                string[] filePaths = txtImageUrl.Text.Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries);
                // Copy image to Images folder
                List<string> NewFilePath = new List<string>();

                foreach (string file in filePaths)
                {
                    string fileName = System.IO.Path.GetFileName(file);
                    savedImagePath = System.IO.Path.Combine(imagesFolder, fileName);

                    // Ensure unique name if file already exists
                    int count = 1;
                    while (File.Exists(savedImagePath))
                    {
                        string fileNameOnly = Path.GetFileNameWithoutExtension(fileName);
                        string extension = Path.GetExtension(fileName);
                        string newFileName = $"{fileNameOnly}_{count}{extension}";
                        savedImagePath = Path.Combine(imagesFolder, newFileName);
                        count++;
                    }

                    File.Copy(file, savedImagePath);
                    NewFilePath.Add(savedImagePath+Environment.NewLine);
                    // Save relative path in DB
                    string relativePath = $"Images/{System.IO.Path.GetFileName(savedImagePath)}";
                }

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
                    ImageUrl = string.Join(Environment.NewLine, NewFilePath),
                    GuestType=guestType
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
            ImageList.ItemsSource = null;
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

        private void Browse_Click(object sender, RoutedEventArgs e)
        {
            var dlg = new OpenFileDialog
            {
                Title = "Select an image",
                Filter = "Image files|*.png;*.jpg;*.jpeg;*.bmp;*.gif|All files|*.*",
                Multiselect = true
            };

            if (dlg.ShowDialog() == true)
            {
                if (dlg.FileNames.Length > 4)
                {
                    MessageBox.Show("You can only select up to 4 images at a time.", "Limit Reached",
                                    MessageBoxButton.OK, MessageBoxImage.Warning);
                    return;
                }
                txtImageUrl.Text = string.Join(Environment.NewLine, dlg.FileNames);
                List<BitmapImage> images = new List<BitmapImage>();

                foreach (string filename in dlg.FileNames)
                {
                    BitmapImage bitmap = new BitmapImage();
                    bitmap.BeginInit();
                    bitmap.UriSource = new Uri(filename);
                    bitmap.CacheOption = BitmapCacheOption.OnLoad;
                    bitmap.EndInit();

                    images.Add(bitmap);
                }                
                ImageList.ItemsSource = images;
            }
        }

    }
}