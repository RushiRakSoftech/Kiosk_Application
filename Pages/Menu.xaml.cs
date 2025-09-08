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
    public partial class Menu : Window
    {
        public Menu()
        {
            InitializeComponent();

            string exePath = AppDomain.CurrentDomain.BaseDirectory;
            string imagePath = System.IO.Path.Combine(exePath, "images", "Logo.png");
            string imagebackground =System.IO.Path.Combine(exePath, "images", "background.avif");

            if (System.IO.File.Exists(imagePath))
            {
                Logo.Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute));
                Uri uri = new Uri(imagebackground, UriKind.Absolute);     
                bgBrush.ImageSource = new BitmapImage(uri);
            }

            RedRoundedButton aboutus = new RedRoundedButton();
            aboutus.Text = FindResource("AboutUsButton").ToString();
            aboutus.Index = 1;
            aboutus.MenuButtonClicked += NavButton_ButtonClicked;
            aboutus.Icon = Geometry.Parse("M135 381 c-98 -45 -140 -152 -96 -246 70 -151 272 -151 342 0 45 96 -1 207 -103 250 -49 20 -94 19 -143 -4z m138 -25 c103 -43 128 -177 48 -257 -112 -113 -296 -12 -267 146 18 94 128 150 219 111z M200 295 c0 -8 5 -15 10 -15 6 0 10 7 10 15 0 8 -4 15 -10 15 -5 0 -10 -7 -10 -15z M160 229 c0 -6 9 -13 20 -16 13 -4 20 -14 20 -30 0 -16 -7 -27 -20 -30 -37 -10 -20 -23 30 -23 50 0 67 13 30 23 -16 4 -20 14 -20 46 0 39 -2 41 -30 41 -16 0 -30 -5 -30 -11z");
            UserControlAboutus.Content = aboutus;


            RedRoundedButton stationOverview = new RedRoundedButton();
            stationOverview.Text = FindResource("StationOverviewButton").ToString();
            stationOverview.Index = 2;
            stationOverview.MenuButtonClicked += NavButton_ButtonClicked;
            stationOverview.Icon = Geometry.Parse("M100 307 c0 -40 -3 -46 -30 -57 -41 -17 -50 -37 -50 -114 0 -37 -4 -66 -10 -66 -5 0 -10 -4 -10 -10 0 -6 73 -10 200 -10 127 0 200 4 200 10 0 6 -4 10 -10 10 -5 0 -10 35 -12 78 l-3 77 -37 20 c-32 17 -37 25 -40 60 l-3 40 -97 3 -98 3 0 -44z m180 -107 c0 -122 -1 -130 -19 -130 -15 0 -21 8 -23 31 -6 64 -70 64 -76 0 -2 -23 -8 -31 -23 -31 -18 0 -19 8 -19 130 l0 130 80 0 80 0 0 -130z m-180 -50 c0 -79 0 -80 -25 -80 -24 0 -25 2 -25 74 0 73 4 83 38 85 9 1 12 -21 12 -79z m234 74 c13 -5 16 -22 16 -80 0 -72 -1 -74 -25 -74 -25 0 -25 1 -25 80 0 79 3 86 34 74z m-116 -127 c3 -22 -1 -27 -17 -27 -15 0 -21 6 -21 23 0 46 33 49 38 4z M150 290 c0 -5 23 -10 50 -10 28 0 50 5 50 10 0 6 -22 10 -50 10 -27 0 -50 -4 -50 -10z M150 250 c0 -5 23 -10 50 -10 28 0 50 5 50 10 0 6 -22 10 -50 10 -27 0 -50 -4 -50 -10z M150 200 c0 -5 23 -10 50 -10 28 0 50 5 50 10 0 6 -22 10 -50 10 -27 0 -50 -4 -50 -10z");
            UserControlStationOverview.Content = stationOverview;

            RedRoundedButton initiatives = new RedRoundedButton();
            initiatives.Text = FindResource("InitiativesButton").ToString();
            initiatives.Index = 3;
            initiatives.MenuButtonClicked += NavButton_ButtonClicked;
            initiatives.Icon = Geometry.Parse("M252 381 c-30 -10 -70 -34 -91 -55 -25 -25 -46 -36 -66 -36 -36 0 -44 -6 -74 -48 -25 -36 -22 -62 8 -62 25 0 151 -126 151 -151 0 -30 26 -33 62 -8 42 29 48 38 48 72 0 19 14 44 40 74 57 66 90 189 58 221 -17 17 -75 14 -136 -7z m126 -29 c7 -45 -28 -132 -70 -178 -69 -74 -72 -75 -139 -8 -33 32 -59 62 -59 66 0 15 83 99 112 114 35 18 96 33 128 31 18 -1 26 -9 28 -25z m-283 -99 c-4 -10 -10 -26 -12 -35 -3 -11 -15 -18 -29 -18 -29 0 -29 3 -7 41 19 32 61 42 48 12z m99 -155 c-10 -16 -31 -7 -68 31 -27 28 -37 45 -32 57 6 15 14 10 56 -31 27 -27 47 -52 44 -57z m76 -12 c0 -15 -45 -56 -61 -56 -5 0 -9 10 -9 23 0 16 9 27 28 34 38 15 42 15 42 -1z M236 314 c-19 -18 -21 -65 -4 -82 17 -17 64 -15 82 4 21 21 20 57 -2 77 -23 21 -56 22 -76 1z m64 -19 c6 -8 9 -23 5 -35 -10 -31 -59 -24 -63 9 -6 37 34 55 58 26z M22 107 c-12 -13 -19 -27 -15 -30 7 -8 53 31 53 45 0 15 -16 8 -38 -15z M40 55 c-24 -25 -41 -48 -37 -52 4 -4 28 14 53 39 26 25 42 48 37 51 -5 4 -29 -14 -53 -38z M92 37 c-12 -13 -19 -27 -15 -30 7 -8 53 31 53 45 0 15 -16 8 -38 -15z");
            UserControlInitiatives.Content = initiatives;

            RedRoundedButton accommodation = new RedRoundedButton();
            accommodation.Text = FindResource("AccommodationButton").ToString();
            accommodation.Index = 4;
            accommodation.MenuButtonClicked += NavButton_ButtonClicked;
            accommodation.Icon = Geometry.Parse("M40 220 l0 -160 180 0 180 0 0 125 0 125 -90 0 -90 0 0 35 0 35 -90 0 -90 0 0 -160z m70 110 c0 -13 -7 -20 -20 -20 -13 0 -20 7 -20 20 0 13 7 20 20 20 13 0 20 -7 20 -20z m70 0 c0 -11 -7 -20 -15 -20 -8 0 -15 9 -15 20 0 11 7 20 15 20 8 0 15 -9 15 -20z m-70 -70 c0 -13 -7 -20 -20 -20 -19 0 -27 20 -13 33 13 14 33 6 33 -13z m70 0 c0 -11 -7 -20 -15 -20 -8 0 -15 9 -15 20 0 11 7 20 15 20 8 0 15 -9 15 -20z m188 -77 l3 -93 -76 0 c-68 0 -75 2 -75 20 0 13 7 20 20 20 11 0 20 7 20 15 0 8 -9 15 -20 15 -13 0 -20 7 -20 19 0 10 9 21 20 24 11 3 20 10 20 17 0 7 -9 14 -20 17 -11 3 -20 14 -20 25 0 17 7 19 73 16 l72 -3 3 -92z m-258 -4 c0 -14 -5 -19 -17 -17 -26 5 -29 38 -4 38 15 0 21 -6 21 -21z m70 1 c0 -11 -7 -20 -15 -20 -8 0 -15 9 -15 20 0 11 7 20 15 20 8 0 15 -9 15 -20z m-70 -70 c0 -13 -7 -20 -20 -20 -13 0 -20 7 -20 20 0 13 7 20 20 20 13 0 20 -7 20 -20z m70 0 c0 -11 -7 -20 -15 -20 -8 0 -15 9 -15 20 0 11 7 20 15 20 8 0 15 -9 15 -20z M295 230 c-8 -14 3 -30 21 -30 8 0 14 9 14 20 0 21 -24 28 -35 10z M290 145 c0 -8 9 -15 20 -15 11 0 20 7 20 15 0 8 -9 15 -20 15 -11 0 -20 -7 -20 -15z");
            UserControlAccommodation.Content = accommodation;

            RedRoundedButton ecoProjects = new RedRoundedButton();
            ecoProjects.Text = FindResource("EcoProjectsButton").ToString();
            ecoProjects.Index = 5;
            ecoProjects.MenuButtonClicked += NavButton_ButtonClicked;
            ecoProjects.Icon = Geometry.Parse("M115 390 c-20 -33 25 -100 67 -100 11 0 18 -8 18 -20 0 -11 -6 -20 -13 -20 -7 0 -52 -40 -100 -88 l-87 -88 38 -37 c38 -37 38 -37 57 -17 15 16 30 20 89 20 l72 0 74 75 c62 62 72 77 60 86 -8 5 -32 8 -52 5 -25 -3 -41 1 -49 11 -7 8 -25 21 -41 29 -32 16 -38 44 -9 44 35 0 71 38 71 76 0 31 -3 34 -28 34 -15 0 -38 -7 -50 -16 -21 -15 -25 -15 -41 0 -20 18 -66 21 -76 6z m63 -26 c22 -15 31 -54 11 -54 -25 0 -49 22 -49 45 0 29 7 31 38 9z m112 -1 c0 -23 -29 -53 -52 -53 -24 0 -23 25 2 50 24 24 50 26 50 3z m-23 -157 c27 -23 27 -25 10 -44 -18 -20 -18 -20 -42 4 -15 15 -36 24 -56 24 -31 0 -32 0 -14 20 24 27 68 25 102 -4z m43 -81 l-64 -65 -72 0 c-52 0 -75 -4 -84 -15 -12 -14 -16 -13 -37 7 l-23 22 42 43 c39 40 46 43 93 43 29 0 55 -3 58 -7 14 -14 -17 -33 -54 -33 -22 0 -39 -4 -39 -10 0 -6 26 -10 58 -10 55 0 60 2 102 45 24 25 53 45 64 45 16 0 6 -15 -44 -65z");
            UserControlEcoProjects.Content = ecoProjects;

            RedRoundedButton communityEngagement = new RedRoundedButton();
            communityEngagement.Text = FindResource("CommunityEngagementButton").ToString();
            communityEngagement.Index = 6;
            communityEngagement.MenuButtonClicked += NavButton_ButtonClicked;
            communityEngagement.Icon = Geometry.Parse("M167 362 c-36 -40 -11 -95 43 -95 36 0 60 23 60 58 0 48 -70 73 -103 37z m66 -24 c7 -21 -4 -38 -23 -38 -23 0 -32 13 -24 34 7 19 40 21 47 4z M58 339 c-22 -12 -24 -62 -4 -78 46 -38 111 25 71 69 -20 22 -41 25 -67 9z m46 -50 c-8 -14 -34 -11 -34 4 0 8 3 17 7 20 9 9 34 -13 27 -24z M295 330 c-27 -29 -10 -74 28 -78 37 -4 57 13 57 49 0 47 -53 65 -85 29z m55 -36 c0 -14 -21 -19 -33 -7 -9 9 13 34 24 27 5 -3 9 -12 9 -20z M100 232 c-55 -6 -60 -15 -60 -108 l0 -84 170 0 170 0 0 89 c0 75 -3 90 -17 96 -21 8 -213 13 -263 7z m92 -39 c17 -15 19 -15 38 2 21 19 50 14 50 -10 0 -8 -15 -32 -34 -53 l-35 -37 -30 29 c-33 32 -46 60 -36 76 9 15 26 12 47 -7z m-82 -22 c0 -10 19 -37 41 -60 l41 -41 -61 0 -61 0 0 60 c0 53 2 60 20 60 13 0 20 -7 20 -19z m240 -41 l0 -60 -62 0 -62 0 42 43 c23 23 42 50 42 60 0 10 8 17 20 17 18 0 20 -7 20 -60z");
            UserControlCommunityEngagement.Content = communityEngagement;

            RedRoundedButton exploreNearBy = new RedRoundedButton();
            exploreNearBy.Text = FindResource("ExploreNearByButton").ToString();
            exploreNearBy.Index = 7;
            exploreNearBy.MenuButtonClicked += NavButton_ButtonClicked;
            exploreNearBy.Icon = Geometry.Parse("M135 376 c-16 -8 -42 -26 -57 -42 -108 -116 -26 -304 131 -304 159 0 241 188 133 304 -51 54 -140 72 -207 42z m145 -28 c48 -25 90 -89 90 -138 0 -49 -42 -113 -90 -137 -56 -29 -84 -29 -140 0 -48 24 -90 88 -90 137 0 49 42 113 90 138 24 12 56 22 70 22 14 0 46 -10 70 -22z M218 279 l-57 -20 -21 -65 c-12 -36 -20 -68 -17 -71 3 -3 35 5 71 17 l65 21 20 62 c12 33 21 65 21 69 0 12 -18 9 -82 -13z m-4 -68 l27 -29 -44 -15 -45 -15 15 44 c8 24 16 44 17 44 1 0 15 -13 30 -29z");
            UserControlExploreNearBy.Content = exploreNearBy;

            RedRoundedButton photoGallery = new RedRoundedButton();
            photoGallery.Text = FindResource("PhotoGalleryButton").ToString();
            photoGallery.Index = 8;
            photoGallery.MenuButtonClicked += NavButton_ButtonClicked;
            photoGallery.Icon = Geometry.Parse("M122 358 c-7 -7 -12 -17 -12 -22 0 -6 -14 -19 -30 -28 -30 -17 -30 -17 -30 -111 0 -127 1 -129 151 -125 104 3 115 5 123 24 5 11 22 28 38 37 28 16 28 17 28 110 0 126 -2 127 -146 127 -72 0 -114 -4 -122 -12z m238 -85 c0 -66 0 -66 -21 -47 -17 15 -23 16 -41 5 -18 -11 -25 -9 -60 26 l-39 38 -30 -32 c-16 -18 -31 -33 -34 -33 -8 0 -6 96 2 103 3 4 55 7 115 7 l108 0 0 -67z m-250 -52 c0 -91 13 -101 123 -101 50 0 76 -4 72 -10 -4 -6 -53 -10 -116 -10 l-109 0 0 88 c0 49 3 92 7 95 17 18 23 2 23 -62z m150 -26 c0 -7 -9 -20 -19 -29 -22 -20 -102 -19 -108 1 -2 6 13 30 33 53 l37 41 29 -27 c15 -15 28 -33 28 -39z m95 -26 c0 -9 -15 -15 -42 -17 -49 -4 -52 2 -21 35 19 21 24 22 42 9 12 -7 21 -20 21 -27z");
            UserControlPhotoGallery.Content = photoGallery;

            RedRoundedButton events = new RedRoundedButton();
            events.Text = FindResource("EventsButton").ToString();
            events.Index = 9;
            events.MenuButtonClicked += NavButton_ButtonClicked;
            events.Icon = Geometry.Parse("M343 356 c-24 -24 -43 -48 -43 -54 0 -5 -9 -12 -20 -15 -11 -3 -20 -12 -20 -21 0 -9 -7 -16 -15 -16 -8 0 -15 -4 -15 -10 0 -5 11 -10 25 -10 18 0 25 5 25 20 0 13 7 20 20 20 13 0 20 7 20 19 0 12 7 18 18 17 10 0 16 6 16 17 -1 10 5 17 17 17 14 0 19 7 19 30 0 17 -1 30 -2 30 -2 0 -22 -20 -45 -44z M217 354 c-3 -20 -13 -44 -22 -54 -9 -10 -12 -21 -7 -24 16 -10 43 31 49 73 7 51 -12 55 -20 5z M276 361 c-4 -5 -2 -12 3 -15 5 -4 12 -2 15 3 4 5 2 12 -3 15 -5 4 -12 2 -15 -3z M160 340 c0 -5 5 -10 10 -10 6 0 10 5 10 10 0 6 -4 10 -10 10 -5 0 -10 -4 -10 -10z M107 284 c-12 -21 -97 -257 -97 -271 0 -10 5 -13 17 -8 10 4 73 27 141 52 67 25 122 49 122 52 0 13 -178 183 -183 175z m63 -94 c0 -9 9 -33 20 -55 11 -21 19 -40 17 -41 -1 -1 -14 -5 -29 -9 -24 -6 -29 -2 -47 34 -20 39 -28 110 -14 124 9 10 53 -33 53 -53z m65 -50 c26 -27 27 -30 8 -30 -12 0 -25 10 -31 25 -21 45 -16 46 23 5z m-125 -26 c24 -49 24 -49 -5 -58 -31 -9 -49 26 -35 70 6 19 13 34 15 34 2 0 13 -20 25 -46z m-50 -63 c0 -6 -4 -13 -10 -16 -5 -3 -10 1 -10 9 0 9 5 16 10 16 6 0 10 -4 10 -9z M360 269 c0 -5 5 -7 10 -4 6 3 10 8 10 11 0 2 -4 4 -10 4 -5 0 -10 -5 -10 -11z M324 226 c-33 -15 -50 -33 -40 -43 3 -4 14 1 24 10 10 10 33 17 51 17 22 0 31 4 29 13 -6 17 -28 19 -64 3z M345 160 c-3 -5 -1 -10 4 -10 6 0 11 5 11 10 0 6 -2 10 -4 10 -3 0 -8 -4 -11 -10z");
            events.IsEnabled = false;
            UserControlEvents.Content = events;

            RedRoundedButton administrator = new RedRoundedButton();
            administrator.Text = FindResource("AdministratorButton").ToString();
            administrator.Index = 10;
            administrator.MenuButtonClicked += NavButton_ButtonClicked;
            administrator.Icon = Geometry.Parse("");
            //("M12,2 C9.79,2 8,3.79 8,6 C8,8.21 9.79,10 12,10 C14.21,10 16,8.21 16,6 C16,3.79 14.21,2 12,2 Z M12,12 C9.33,12 4,13.34 4,16 V20 H20 V16 C20,13.34 14.67,12 12,12 Z");
            UserControlAdministrator.Content = administrator;

        }

        private void NavButton_ButtonClicked(object sender, MenuButtonClickedEventArgs e)
        {
            MainWindow main = new MainWindow(e.Index);
            main.Show();
            this.Close();
        } 

         private void HomeButton_Click(object sender, RoutedEventArgs e)
        {            
            WelcomeWindow mainWin = new WelcomeWindow();
            mainWin.Show();
            this.Close();
        }    
       
    }
}