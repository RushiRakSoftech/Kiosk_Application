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

namespace Kiosk_Application
{
    public partial class WelcomeWindow : Window
    {
        public WelcomeWindow()
        {
            InitializeComponent();
            string exePath = AppDomain.CurrentDomain.BaseDirectory;
            string imagePath = System.IO.Path.Combine(exePath, "images", "Logo.png");
            string imagePathHQ = System.IO.Path.Combine(exePath, "images", "HQ.png");
            string imagebackground =System.IO.Path.Combine(exePath, "images", "background.avif");

            if (System.IO.File.Exists(imagePath))
            {
                Logo.Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute));
                HQLogo.Source = new BitmapImage(new Uri(imagePathHQ, UriKind.Absolute));
                Uri uri = new Uri(imagebackground, UriKind.Absolute);     
                bgBrush.ImageSource = new BitmapImage(uri);
            }
            LoadLanguage("en"); // Default English
            cmbLanguage.SelectedIndex = 0;
        }

        private void ExploreButton_Click(object sender, RoutedEventArgs e)
        {
            // Open MainWindow
            Menu main = new Menu();
            main.Show();
            this.Close();
        }

        private void cmbLanguage_SelectionChanged(object sender, System.Windows.Controls.SelectionChangedEventArgs e)
        {
            if (cmbLanguage.SelectedItem is System.Windows.Controls.ComboBoxItem selectedItem)
            {
                string lang = selectedItem.Tag.ToString();
                LanguageManager.CurrentLanguage = lang;
                LoadLanguage(lang);
            }
        }

        private void LoadLanguage(string lang)
        {
            // Clear current resources
            Application.Current.Resources.MergedDictionaries.Clear();

            // Load selected language dictionary
            var dict = new ResourceDictionary();
            switch (lang)
            {
                case "hi":
                    dict.Source = new Uri("Resources/StringResources.hi.xaml", UriKind.Relative);
                    break;
                default:
                    dict.Source = new Uri("Resources/StringResources.en.xaml", UriKind.Relative);
                    break;
            }

             Application.Current.Resources.MergedDictionaries.Add(dict);
        }
    }

       
}