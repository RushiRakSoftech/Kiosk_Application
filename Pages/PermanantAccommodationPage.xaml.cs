using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kiosk_Application.Pages
{
    public partial class PermanantAccommodationPage : Page
    {
        public PermanantAccommodationPage()
        {
            InitializeComponent();
            LoadAccommodationTypes();
        }

        private void LoadAccommodationTypes()
        {
            // Example data (in real case, load from DB)
            var types = new List<string> { "Type 1", "Type 2", "Type 3", "Type 4" };

            foreach (var type in types)
            {
                Border border = new Border
                {
                    BorderBrush = Brushes.Red,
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
                                Text = type,
                                FontSize = 18,
                                FontWeight = FontWeights.Bold,
                                Foreground = Brushes.Red,
                                HorizontalAlignment = HorizontalAlignment.Center
                            },
                            new TextBlock
                            {
                                Text = "Quarter",
                                FontSize = 14,
                                Foreground = Brushes.Black,
                                HorizontalAlignment = HorizontalAlignment.Center
                            }
                        }
                    },
                    Background = Brushes.Transparent,
                    BorderThickness = new Thickness(0),
                    Tag = type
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
                MessageBox.Show($"You selected: {selectedType}", "Accommodation Type");
                // TODO: Navigate to next page with details
            }
        }
    }
}