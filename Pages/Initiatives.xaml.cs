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
    /// Interaction logic for Initiatives.xaml
    /// </summary>
    public partial class Initiatives : Page
    {
        public Initiatives()
        {
            InitializeComponent();

            string exePath = AppDomain.CurrentDomain.BaseDirectory;
            string imagePath_SarvatraNagar = System.IO.Path.Combine(exePath, "images/Initiatives", "Sarvatra_Nagar.png");
            string imagePath_Garden_City = System.IO.Path.Combine(exePath, "images/Initiatives", "Garden_City.png");
            string imagePath_AshokNagar = System.IO.Path.Combine(exePath, "images/Initiatives", "AshokNagar.png");
            string imagePath_ShivajiEnclave = System.IO.Path.Combine(exePath, "images/Initiatives", "ShivajiEnclave.png");

            string imagePath_RainWater_H_F = System.IO.Path.Combine(exePath, "images/Initiatives", "RainWater_H_1.png");
            string imagePath_RainWater_H_S = System.IO.Path.Combine(exePath, "images/Initiatives", "RainWater_H_2.png");

            string imagePath_GardenCity = System.IO.Path.Combine(exePath, "images/Initiatives", "GardenCity.png");
            string imagePath_Regt = System.IO.Path.Combine(exePath, "images/Initiatives", "126_LT_AD_REGT.png");
            string imagePath_Fad = System.IO.Path.Combine(exePath, "images/Initiatives", "29_FAD.png");
            string imagePath_Cod = System.IO.Path.Combine(exePath, "images/Initiatives", "COD_DehuRoad.png");

            string imagePath_CheckDam = System.IO.Path.Combine(exePath, "images/Initiatives", "Check_Dam.png");
            string imagePath_SeatingArng = System.IO.Path.Combine(exePath, "images/Initiatives", "Seating_Arng.png");
            string imagePath_BoatingFacilities = System.IO.Path.Combine(exePath, "images/Initiatives", "BoatingFaclities.png");

            string imagePath_STP_F = System.IO.Path.Combine(exePath, "images/Initiatives", "STP_1.png");
            string imagePath_STP_S = System.IO.Path.Combine(exePath, "images/Initiatives", "STP_2.png");

            string imagePath_RO_F = System.IO.Path.Combine(exePath, "images/Initiatives", "RO_1.png");
            string imagePath_RO_S = System.IO.Path.Combine(exePath, "images/Initiatives", "RO_2.png");
            string imagePath_RO_T = System.IO.Path.Combine(exePath, "images/Initiatives", "RO_3.png");

            string imagePath_Water_Con_H_F = System.IO.Path.Combine(exePath, "images/Initiatives", "WaterCon_H_1.png");
            string imagePath_Water_Con_H_S = System.IO.Path.Combine(exePath, "images/Initiatives", "WaterCon_H_2.png");
            string imagePath_Water_Con_H_T = System.IO.Path.Combine(exePath, "images/Initiatives", "WaterCon_H_3.png");

            string imagePath_PumpHouse = System.IO.Path.Combine(exePath, "images/Initiatives", "PumpHouse.png");
            string imagePath_WaterIntake = System.IO.Path.Combine(exePath, "images/Initiatives", "WaterIntake.png");

            Sarvatra_Nagar.Source = new BitmapImage(new Uri(imagePath_SarvatraNagar, UriKind.Absolute));
            Garden_City.Source = new BitmapImage(new Uri(imagePath_Garden_City, UriKind.Absolute));
            Ashok_Nagar.Source = new BitmapImage(new Uri(imagePath_AshokNagar, UriKind.Absolute));
            SHIVAJI_ENCLAVE.Source = new BitmapImage(new Uri(imagePath_ShivajiEnclave, UriKind.Absolute));

            RainWater_HF.Source = new BitmapImage(new Uri(imagePath_RainWater_H_F, UriKind.Absolute));
            RainWater_HS.Source = new BitmapImage(new Uri(imagePath_RainWater_H_S, UriKind.Absolute));

            GardenCity.Source = new BitmapImage(new Uri(imagePath_GardenCity, UriKind.Absolute));
            REGT.Source = new BitmapImage(new Uri(imagePath_Regt, UriKind.Absolute));
            FAD.Source = new BitmapImage(new Uri(imagePath_Fad, UriKind.Absolute));
            COD.Source = new BitmapImage(new Uri(imagePath_Cod, UriKind.Absolute));

            CheckDam.Source = new BitmapImage(new Uri(imagePath_CheckDam, UriKind.Absolute));
            SeatingArng.Source = new BitmapImage(new Uri(imagePath_SeatingArng, UriKind.Absolute));
            BoatingFacilities.Source = new BitmapImage(new Uri(imagePath_BoatingFacilities, UriKind.Absolute));

            STP_F.Source = new BitmapImage(new Uri(imagePath_STP_F, UriKind.Absolute));
            STP_S.Source = new BitmapImage(new Uri(imagePath_STP_S, UriKind.Absolute));

            RO_F.Source = new BitmapImage(new Uri(imagePath_RO_F, UriKind.Absolute));
            RO_S.Source = new BitmapImage(new Uri(imagePath_RO_S, UriKind.Absolute));
            RO_T.Source = new BitmapImage(new Uri(imagePath_RO_T, UriKind.Absolute));

            Water_Con_H_F.Source = new BitmapImage(new Uri(imagePath_Water_Con_H_F, UriKind.Absolute));
            Water_Con_H_S.Source = new BitmapImage(new Uri(imagePath_Water_Con_H_S, UriKind.Absolute));
            Water_Con_H_T.Source = new BitmapImage(new Uri(imagePath_Water_Con_H_T, UriKind.Absolute));

            PumpHouse.Source = new BitmapImage(new Uri(imagePath_PumpHouse, UriKind.Absolute));
            WaterIntake.Source = new BitmapImage(new Uri(imagePath_WaterIntake, UriKind.Absolute));
        }
    }
}
