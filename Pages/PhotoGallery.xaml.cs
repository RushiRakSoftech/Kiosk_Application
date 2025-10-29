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
    /// Interaction logic for PhotoGallery.xaml
    /// </summary>
    public partial class PhotoGallery : Page
    {
        public PhotoGallery()
        {
            InitializeComponent();

            string exePath = AppDomain.CurrentDomain.BaseDirectory;

            string imagePath_Photo1 = System.IO.Path.Combine(exePath, "images/PhotoGallery", "Rectangle_1.jpg");
            string imagePath_Photo2 = System.IO.Path.Combine(exePath, "images/PhotoGallery", "Rectangle_2.png");
            string imagePath_Photo3 = System.IO.Path.Combine(exePath, "images/PhotoGallery", "Rectangle_3.png");
            string imagePath_Photo4 = System.IO.Path.Combine(exePath, "images/PhotoGallery", "Rectangle_4.png");
            string imagePath_Photo5 = System.IO.Path.Combine(exePath, "images/PhotoGallery", "Rectangle_5.png");
            string imagePath_Photo6 = System.IO.Path.Combine(exePath, "images/PhotoGallery", "Rectangle_6.png");
            string imagePath_Photo7 = System.IO.Path.Combine(exePath, "images/PhotoGallery", "Rectangle_7.png");

            Photo1.Source = new BitmapImage(new Uri(imagePath_Photo1, UriKind.Absolute));
            Photo2.Source = new BitmapImage(new Uri(imagePath_Photo2, UriKind.Absolute));
            Photo3.Source = new BitmapImage(new Uri(imagePath_Photo3, UriKind.Absolute));
            Photo4.Source = new BitmapImage(new Uri(imagePath_Photo4, UriKind.Absolute));
            Photo5.Source = new BitmapImage(new Uri(imagePath_Photo5, UriKind.Absolute));
            Photo6.Source = new BitmapImage(new Uri(imagePath_Photo6, UriKind.Absolute));
            Photo7.Source = new BitmapImage(new Uri(imagePath_Photo7, UriKind.Absolute));
        }
    }
}
