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
    /// Interaction logic for StationOverview.xaml
    /// </summary>
    public partial class StationOverview : Page
    {
        public StationOverview()
        {
            InitializeComponent();

            string exePath = AppDomain.CurrentDomain.BaseDirectory;

            string imagePath_UtilityShop = System.IO.Path.Combine(exePath, "images/EcoProject", "UtilityShop.png");
            string imagePath_StnFitness = System.IO.Path.Combine(exePath, "images/EcoProject", "StnFitness.png");
            string imagePath_Restorant = System.IO.Path.Combine(exePath, "images/EcoProject", "Restorant.png");
            string imagePath_Cafe = System.IO.Path.Combine(exePath, "images/EcoProject", "Cafe.png");

            string imagePath_SrikumarWelfaceCom = System.IO.Path.Combine(exePath, "images/EcoProject", "SrikumarWelfaceCom.png");
            string imagePath_SwimmingPool = System.IO.Path.Combine(exePath, "images/EcoProject", "SwimmingPool.png");

            string imagePath_DehuWellnessCenter = System.IO.Path.Combine(exePath, "images/EcoProject", "DehuWellnessCenter.png");
            string imagePath_Theater = System.IO.Path.Combine(exePath, "images/EcoProject", "Theater.png");
            string imagePath_StationCanten = System.IO.Path.Combine(exePath, "images/EcoProject", "StationCanten.png");
            string imagePath_SkatingTrack = System.IO.Path.Combine(exePath, "images/EcoProject", "SkatingTrack.png");
            string imagePath_SquashCourt = System.IO.Path.Combine(exePath, "images/EcoProject", "SquashCourt.png");
            string imagePath_Badmintion = System.IO.Path.Combine(exePath, "images/EcoProject", "Badmintion.png");

            string imagePath_School_F = System.IO.Path.Combine(exePath, "images/EcoProject", "School_1.png");
            string imagePath_School_S = System.IO.Path.Combine(exePath, "images/EcoProject", "School_2.png");

            string imagePath_Toilet_F = System.IO.Path.Combine(exePath, "images/EcoProject", "Toilet_1.png");
            string imagePath_Toilet_S = System.IO.Path.Combine(exePath, "images/EcoProject", "Toilet_2.png");

            UtilityShop.Source = new BitmapImage(new Uri(imagePath_UtilityShop, UriKind.Absolute));
            StnFitness.Source = new BitmapImage(new Uri(imagePath_StnFitness, UriKind.Absolute));
            Restorant.Source = new BitmapImage(new Uri(imagePath_Restorant, UriKind.Absolute));
            Cafe.Source = new BitmapImage(new Uri(imagePath_Cafe, UriKind.Absolute));

            SrikumarWelfaceCom.Source = new BitmapImage(new Uri(imagePath_SrikumarWelfaceCom, UriKind.Absolute));
            StnFitness_S.Source = new BitmapImage(new Uri(imagePath_StnFitness, UriKind.Absolute));
            SwimmingPool.Source = new BitmapImage(new Uri(imagePath_SwimmingPool, UriKind.Absolute));
            DehuWellnessCenter.Source = new BitmapImage(new Uri(imagePath_DehuWellnessCenter, UriKind.Absolute));
            Theater.Source = new BitmapImage(new Uri(imagePath_Theater, UriKind.Absolute));
            StationCanten.Source = new BitmapImage(new Uri(imagePath_StationCanten, UriKind.Absolute));
            SkatingTrack.Source = new BitmapImage(new Uri(imagePath_SkatingTrack, UriKind.Absolute));
            SquashCourt.Source = new BitmapImage(new Uri(imagePath_SquashCourt, UriKind.Absolute));
            Badmintion.Source = new BitmapImage(new Uri(imagePath_Badmintion, UriKind.Absolute));

            School_F.Source = new BitmapImage(new Uri(imagePath_School_F, UriKind.Absolute));
            School_S.Source = new BitmapImage(new Uri(imagePath_School_S, UriKind.Absolute));

            Toilet_F.Source = new BitmapImage(new Uri(imagePath_Toilet_F, UriKind.Absolute));
            Toilet_S.Source = new BitmapImage(new Uri(imagePath_Toilet_S, UriKind.Absolute));
        }
    }
}
