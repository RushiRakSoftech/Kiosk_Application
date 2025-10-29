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
    /// Interaction logic for Page4.xaml
    /// </summary>
    public partial class EcoProjects : Page
    {
        public EcoProjects()
        {
            InitializeComponent();

            string exePath = AppDomain.CurrentDomain.BaseDirectory;

            string imagePath_FoothPath_F = System.IO.Path.Combine(exePath, "images/EcoProject", "FootPath_1.png");
            string imagePath_FoothPath_S = System.IO.Path.Combine(exePath, "images/EcoProject", "FootPath_2.png");
            string imagePath_FoothPath_T = System.IO.Path.Combine(exePath, "images/EcoProject", "FootPath_3.png");
            string imagePath_BusStand = System.IO.Path.Combine(exePath, "images/EcoProject", "BusStand.png");

            string imagePath_Firastation_F = System.IO.Path.Combine(exePath, "images/EcoProject", "Forestation_1.png");
            string imagePath_Firastation_S = System.IO.Path.Combine(exePath, "images/EcoProject", "Forestation_2.png");
            string imagePath_Firastation_T = System.IO.Path.Combine(exePath, "images/EcoProject", "Forestation_3.png");
            string imagePath_Firastation_Fo = System.IO.Path.Combine(exePath, "images/EcoProject", "Forestation_4.png");

            string imagePath_Flowering_F = System.IO.Path.Combine(exePath, "images/EcoProject", "Flowering_1.png");
            string imagePath_Flowering_S = System.IO.Path.Combine(exePath, "images/EcoProject", "Flowering_2.png");

            string imagePath_Garden_F = System.IO.Path.Combine(exePath, "images/EcoProject", "Garden_1.png");
            string imagePath_Garden_S = System.IO.Path.Combine(exePath, "images/EcoProject", "Garden_2.png");

            string imagePath_REnergy_F = System.IO.Path.Combine(exePath, "images/EcoProject", "REnergy_1.png");

            string imagePath_REnergy_S = System.IO.Path.Combine(exePath, "images/EcoProject", "REnergy_2.png");
            string imagePath_REnergy_T = System.IO.Path.Combine(exePath, "images/EcoProject", "REnergy_3.png");

            string imagePath_SolarGeyseer = System.IO.Path.Combine(exePath, "images/EcoProject", "SolarGeyseer.png");
            string imagePath_SolarCatEye = System.IO.Path.Combine(exePath, "images/EcoProject", "SolarCatEye.png");
            string imagePath_SolarStreetLights = System.IO.Path.Combine(exePath, "images/EcoProject", "SolarStreetLights.png");

            string imagePath_PlayGround_F = System.IO.Path.Combine(exePath, "images/EcoProject", "PlayGround_1.png");
            string imagePath_PlayGround_S = System.IO.Path.Combine(exePath, "images/EcoProject", "PlayGround_2.png");
            string imagePath_PlayGround_T = System.IO.Path.Combine(exePath, "images/EcoProject", "PlayGround_3.png");
            string imagePath_PlayGround_Fo = System.IO.Path.Combine(exePath, "images/EcoProject", "PlayGround_4.png");

            string imagePath_SkatingTrack = System.IO.Path.Combine(exePath, "images/EcoProject", "SkatingTrack.png");
            string imagePath_Tracking = System.IO.Path.Combine(exePath, "images/EcoProject", "Tracking.png");

            string imagePath_TreePlantation_F = System.IO.Path.Combine(exePath, "images/EcoProject", "TreePlantation_1.png");
            string imagePath_TreePlantation_S = System.IO.Path.Combine(exePath, "images/EcoProject", "TreePlantation_2.png");

            string imagePath_Hazard_F = System.IO.Path.Combine(exePath, "images/EcoProject", "Hazard_1.png");
            string imagePath_Hazard_S = System.IO.Path.Combine(exePath, "images/EcoProject", "Hazard_2.png");
            string imagePath_Hazard_T = System.IO.Path.Combine(exePath, "images/EcoProject", "Hazard_3.png");
            string imagePath_Hazard_Fo = System.IO.Path.Combine(exePath, "images/EcoProject", "Hazard_4.png");
            string imagePath_Hazard_Fi = System.IO.Path.Combine(exePath, "images/EcoProject", "Hazard_5.png");
            string imagePath_Hazard_Si = System.IO.Path.Combine(exePath, "images/EcoProject", "Hazard_6.png");

            string imagePath_WestD_F = System.IO.Path.Combine(exePath, "images/EcoProject", "WestD_1.png");
            string imagePath_WestD_S = System.IO.Path.Combine(exePath, "images/EcoProject", "WestD_2.png");
            string imagePath_WestD_T = System.IO.Path.Combine(exePath, "images/EcoProject", "WestD_3.png");
            string imagePath_WestD_Fo = System.IO.Path.Combine(exePath, "images/EcoProject", "WestD_4.png");

            string imagePath_WestD_Fi = System.IO.Path.Combine(exePath, "images/EcoProject", "WestD_5.png");
            string imagePath_WestD_Si = System.IO.Path.Combine(exePath, "images/EcoProject", "WestD_6.png");
            string imagePath_WestD_Sv= System.IO.Path.Combine(exePath, "images/EcoProject", "WestD_7.png");
            string imagePath_WestD_E = System.IO.Path.Combine(exePath, "images/EcoProject", "WestD_8.png");

            string imagePath_Tublight = System.IO.Path.Combine(exePath, "images/EcoProject", "Tublight.png");
            string imagePath_AC = System.IO.Path.Combine(exePath, "images/EcoProject", "AC.png");
            string imagePath_Fan = System.IO.Path.Combine(exePath, "images/EcoProject", "Fan.png");
            string imagePath_EV = System.IO.Path.Combine(exePath, "images/EcoProject", "EV.png");

            string imagePath_E_Reckshaw = System.IO.Path.Combine(exePath, "images/EcoProject", "E_Reckshaw.png");
            string imagePath_E_Bick = System.IO.Path.Combine(exePath, "images/EcoProject", "E_Bick.png");
            string imagePath_E_Scooter = System.IO.Path.Combine(exePath, "images/EcoProject", "E_Scooter.png");

            string imagePath_Cleanliness_F = System.IO.Path.Combine(exePath, "images/EcoProject", "Cleanliness_1.png");
            string imagePath_Cleanliness_S = System.IO.Path.Combine(exePath, "images/EcoProject", "Cleanliness_2.png");
            string imagePath_Cleanliness_T = System.IO.Path.Combine(exePath, "images/EcoProject", "Cleanliness_3.png");
            string imagePath_Cleanliness_Fo = System.IO.Path.Combine(exePath, "images/EcoProject", "Cleanliness_4.png");

            string imagePath_SpcAbled_F = System.IO.Path.Combine(exePath, "images/EcoProject", "SpcAbled_1.png");
            string imagePath_SpcAbled_S = System.IO.Path.Combine(exePath, "images/EcoProject", "SpcAbled_2.png");
            string imagePath_Theater = System.IO.Path.Combine(exePath, "images/EcoProject", "Theater.png");
            string imagePath_Truck = System.IO.Path.Combine(exePath, "images/EcoProject", "Truck.png");

            string imagePath_Awerness_F = System.IO.Path.Combine(exePath, "images/EcoProject", "Awerness_1.png");
            string imagePath_Awerness_S = System.IO.Path.Combine(exePath, "images/EcoProject", "Awerness_2.png");
            string imagePath_Awerness_T = System.IO.Path.Combine(exePath, "images/EcoProject", "Awerness_3.png");
            string imagePath_Awerness_Fo = System.IO.Path.Combine(exePath, "images/EcoProject", "Awerness_4.png");

            string imagePath_Board_F = System.IO.Path.Combine(exePath, "images/EcoProject", "Board_1.png");
            string imagePath_Board_S = System.IO.Path.Combine(exePath, "images/EcoProject", "Board_2.png");
            string imagePath_Board_T = System.IO.Path.Combine(exePath, "images/EcoProject", "Board_3.png");
            string imagePath_Board_Fo = System.IO.Path.Combine(exePath, "images/EcoProject", "Board_4.png");

            FoothPath_F.Source = new BitmapImage(new Uri(imagePath_FoothPath_F, UriKind.Absolute));
            FoothPath_S.Source = new BitmapImage(new Uri(imagePath_FoothPath_S, UriKind.Absolute));
            FoothPath_T.Source = new BitmapImage(new Uri(imagePath_FoothPath_T, UriKind.Absolute));
            BusStand.Source = new BitmapImage(new Uri(imagePath_BusStand, UriKind.Absolute));

            Firastation_F.Source = new BitmapImage(new Uri(imagePath_Firastation_F, UriKind.Absolute));
            Firastation_S.Source = new BitmapImage(new Uri(imagePath_Firastation_S, UriKind.Absolute));
            Firastation_T.Source = new BitmapImage(new Uri(imagePath_Firastation_T, UriKind.Absolute));
            Firastation_Fo.Source = new BitmapImage(new Uri(imagePath_Firastation_Fo, UriKind.Absolute));

            Flowering_F.Source = new BitmapImage(new Uri(imagePath_Flowering_F, UriKind.Absolute));
            Flowering_S.Source = new BitmapImage(new Uri(imagePath_Flowering_S, UriKind.Absolute));

            Garden_F.Source = new BitmapImage(new Uri(imagePath_Garden_F, UriKind.Absolute));
            Garden_S.Source = new BitmapImage(new Uri(imagePath_Garden_S, UriKind.Absolute));

            REnergy_F.Source = new BitmapImage(new Uri(imagePath_REnergy_F, UriKind.Absolute));

            REnergy_S.Source = new BitmapImage(new Uri(imagePath_REnergy_S, UriKind.Absolute));
            REnergy_T.Source = new BitmapImage(new Uri(imagePath_REnergy_T, UriKind.Absolute));

            SolarGeyseer.Source = new BitmapImage(new Uri(imagePath_SolarGeyseer, UriKind.Absolute));
            SolarCatEye.Source = new BitmapImage(new Uri(imagePath_SolarCatEye, UriKind.Absolute));
            SolarStreetLights.Source = new BitmapImage(new Uri(imagePath_SolarStreetLights, UriKind.Absolute));

            PlayGround_F.Source = new BitmapImage(new Uri(imagePath_PlayGround_F, UriKind.Absolute));
            PlayGround_S.Source = new BitmapImage(new Uri(imagePath_PlayGround_S, UriKind.Absolute));
            PlayGround_T.Source = new BitmapImage(new Uri(imagePath_PlayGround_T, UriKind.Absolute));
            PlayGround_Fo.Source = new BitmapImage(new Uri(imagePath_PlayGround_Fo, UriKind.Absolute));

            SkatingTrack.Source = new BitmapImage(new Uri(imagePath_SkatingTrack, UriKind.Absolute));
            Tracking.Source = new BitmapImage(new Uri(imagePath_Tracking, UriKind.Absolute));

            //TreePlantation_F.Source = new BitmapImage(new Uri(imagePath_TreePlantation_F, UriKind.Absolute));
            //TreePlantation_S.Source = new BitmapImage(new Uri(imagePath_TreePlantation_S, UriKind.Absolute));

            //Hazard_F.Source = new BitmapImage(new Uri(imagePath_Hazard_F, UriKind.Absolute));
            //Hazard_S.Source = new BitmapImage(new Uri(imagePath_Hazard_S, UriKind.Absolute));
            //Hazard_T.Source = new BitmapImage(new Uri(imagePath_Hazard_T, UriKind.Absolute));
            //Hazard_Fo.Source = new BitmapImage(new Uri(imagePath_Hazard_Fo, UriKind.Absolute));
            //Hazard_Fi.Source = new BitmapImage(new Uri(imagePath_Hazard_Fi, UriKind.Absolute));
            //Hazard_Si.Source = new BitmapImage(new Uri(imagePath_Hazard_Si, UriKind.Absolute));

            //WestD_F.Source = new BitmapImage(new Uri(imagePath_WestD_F, UriKind.Absolute));
            //WestD_S.Source = new BitmapImage(new Uri(imagePath_WestD_S, UriKind.Absolute));
            //WestD_T.Source = new BitmapImage(new Uri(imagePath_WestD_T, UriKind.Absolute));
            //WestD_Fo.Source = new BitmapImage(new Uri(imagePath_WestD_Fo, UriKind.Absolute));

            //WestD_Fi.Source = new BitmapImage(new Uri(imagePath_WestD_Fi, UriKind.Absolute));
            //WestD_Si.Source = new BitmapImage(new Uri(imagePath_WestD_Si, UriKind.Absolute));
            //WestD_Sv.Source = new BitmapImage(new Uri(imagePath_WestD_Sv, UriKind.Absolute));
            //WestD_E.Source = new BitmapImage(new Uri(imagePath_WestD_E, UriKind.Absolute));

            //TubLight.Source = new BitmapImage(new Uri(imagePath_Tublight, UriKind.Absolute));
            //AC.Source = new BitmapImage(new Uri(imagePath_AC, UriKind.Absolute));
            //Fan.Source = new BitmapImage(new Uri(imagePath_Fan, UriKind.Absolute));
            //EV.Source = new BitmapImage(new Uri(imagePath_EV, UriKind.Absolute));

            //E_Reckshaw.Source = new BitmapImage(new Uri(imagePath_E_Reckshaw, UriKind.Absolute));
            //E_Bick.Source = new BitmapImage(new Uri(imagePath_E_Bick, UriKind.Absolute));
            //E_Scooter.Source = new BitmapImage(new Uri(imagePath_E_Scooter, UriKind.Absolute));

            //Cleanliness_F.Source = new BitmapImage(new Uri(imagePath_Cleanliness_F, UriKind.Absolute));
            //Cleanliness_S.Source = new BitmapImage(new Uri(imagePath_Cleanliness_S, UriKind.Absolute));
            //Cleanliness_T.Source = new BitmapImage(new Uri(imagePath_Cleanliness_T, UriKind.Absolute));
            //Cleanliness_Fo.Source = new BitmapImage(new Uri(imagePath_Cleanliness_Fo, UriKind.Absolute));

            //SpcAbled_F.Source = new BitmapImage(new Uri(imagePath_SpcAbled_F, UriKind.Absolute));
            //SpcAbled_S.Source = new BitmapImage(new Uri(imagePath_SpcAbled_S, UriKind.Absolute));
            //Theater.Source = new BitmapImage(new Uri(imagePath_Theater, UriKind.Absolute));
            //Truck.Source = new BitmapImage(new Uri(imagePath_Truck, UriKind.Absolute));

            //Awerness_F.Source = new BitmapImage(new Uri(imagePath_Awerness_F, UriKind.Absolute));
            //Awerness_S.Source = new BitmapImage(new Uri(imagePath_Awerness_S, UriKind.Absolute));
            //Awerness_T.Source = new BitmapImage(new Uri(imagePath_Awerness_T, UriKind.Absolute));
            //Awerness_Fo.Source = new BitmapImage(new Uri(imagePath_Awerness_Fo, UriKind.Absolute));

            //Board_F.Source = new BitmapImage(new Uri(imagePath_Board_F, UriKind.Absolute));
            //Board_S.Source = new BitmapImage(new Uri(imagePath_Board_S, UriKind.Absolute));
            //Board_T.Source = new BitmapImage(new Uri(imagePath_Board_T, UriKind.Absolute));
            //Board_Fo.Source = new BitmapImage(new Uri(imagePath_Board_Fo, UriKind.Absolute));
        }
    }
}
