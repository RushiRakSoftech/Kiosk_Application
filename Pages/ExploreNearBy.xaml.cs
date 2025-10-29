using Kiosk_Application.Pages.ExploreNearByPopups;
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

namespace Kiosk_Application.Pages
{
    /// <summary>
    /// Interaction logic for ExploreNearBy.xaml
    /// </summary>
    public partial class ExploreNearBy : Page
    {

        private dynamic[] data;

        public ExploreNearBy()
        {
            InitializeComponent();

            string exePath = AppDomain.CurrentDomain.BaseDirectory;

            string imagePath_ganpati = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "ganpati.jpg");
            string imagePath_ganpati_S = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "ganpati_1.jpg");
            string imagePath_ganpati_L = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "ganpati_location.png");

            string imagePath_karla = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "karla.jpg");
            string imagePath_karla_F = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "karla_1.jpg");
            string imagePath_karla_L = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "karla_location.png");

            string imagePath_pawana = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "pawana.jpg");
            string imagePath_pawana_F = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "PawanaLake.jpg");
            string imagePath_pawana_L = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "PawanaLake_Location.png");

            string imagePath_Sinhagad = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "Sinhagad.jpg");
            string imagePath_Sinhagad_F = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "Sinhagad_1.jpg");
            string imagePath_Sinhagad_L = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "Sinhagad_Location.png");

            string imagePath_icici = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "icici.jpg");
            string imagePath_hdfc = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "hdfc.jpg");
            string imagePath_indianBank = System.IO.Path.Combine(exePath, "images/ExploreNearBy", "IndianBank.jpg");

            Ganpati.Source = new BitmapImage(new Uri(imagePath_ganpati, UriKind.Absolute));
            Karla.Source = new BitmapImage(new Uri(imagePath_karla, UriKind.Absolute));
            Pawana.Source = new BitmapImage(new Uri(imagePath_pawana, UriKind.Absolute));
            Sinhagad.Source = new BitmapImage(new Uri(imagePath_Sinhagad, UriKind.Absolute));

            ICICI.Source = new BitmapImage(new Uri(imagePath_icici, UriKind.Absolute));
            HDFC.Source = new BitmapImage(new Uri(imagePath_hdfc, UriKind.Absolute));
            Indian.Source = new BitmapImage(new Uri(imagePath_indianBank, UriKind.Absolute));

            data = new[]
            {
                new
                {
                    img_1 = imagePath_ganpati,
                    img_location = imagePath_ganpati_L,
                    title = Application.Current.Resources["Ganpati"] as string,
                    desc = Application.Current.Resources["Ganpati_info"] as string,
                    history = Application.Current.Resources["Ganpati_history"] as string,
                    tag = "Ganpati"
                },

                new
                {
                    img_1 = imagePath_karla_F,
                    img_location = imagePath_karla_L,
                    title = Application.Current.Resources["Karla"] as string,
                    desc = Application.Current.Resources["Karla_info"] as string,
                    history = Application.Current.Resources["Karla_history"] as string,
                    tag = "Karla"
                },

                new
                {
                    img_1 = imagePath_pawana_F,
                    img_location = imagePath_pawana_L,
                    title = Application.Current.Resources["Pawana"] as string,
                    desc = Application.Current.Resources["Pawana_info"] as string,
                    history = Application.Current.Resources["Pawana_history"] as string,
                    tag = "Pawana"
                },

                new
                {
                    img_1 = imagePath_Sinhagad_F,
                    img_location = imagePath_Sinhagad_L,
                    title = Application.Current.Resources["Sinhagad"] as string,
                    desc = Application.Current.Resources["Sinhagad_info"] as string,
                    history = Application.Current.Resources["Sinhagad_history"] as string,
                    tag = "Sinhagad"
                }
            };

        }

        private void StackPanel_Click(object sender, MouseButtonEventArgs e)
        {
            e.Handled = true;

            var panel = sender as StackPanel;
            var tag = panel?.Tag?.ToString();

            var item = data.FirstOrDefault(d => d.tag == tag);

            switch (tag)
            {
                case "Ganpati":
                    ExploreNearByWindow Ganpati = new ExploreNearByWindow(item);
                    Ganpati.Show();
                    break;

                case "Karla":
                    ExploreNearByWindow Karla = new ExploreNearByWindow(item);
                    Karla.Show();
                    break;

                case "Pawana":
                    ExploreNearByWindow Pawana = new ExploreNearByWindow(item);
                    Pawana.Show();
                    break;

                case "Sinhagad":
                    ExploreNearByWindow Sinhagad = new ExploreNearByWindow(item);
                    Sinhagad.Show();
                    break;
            }
        }
    }
}
