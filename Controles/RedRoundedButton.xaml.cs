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
    public partial class RedRoundedButton : UserControl
    {
        public RedRoundedButton()
        {
            InitializeComponent();
        }
        public string Text
        {
            get { return (string)GetValue(TextProperty); }
            set { SetValue(TextProperty, value); }
        }
        public static readonly DependencyProperty TextProperty = DependencyProperty.Register("Text", typeof(string), typeof(RedRoundedButton));


        public int Index
        {
            get { return (int)GetValue(IntProperty); }
            set { SetValue(IntProperty, value); }
        }
        public static readonly DependencyProperty IntProperty = DependencyProperty.Register("Index", typeof(int), typeof(RedRoundedButton));

        public Geometry Icon
        {
            get { return (Geometry)GetValue(IconProperty); }
            set { SetValue(IconProperty, value); }
        }
        public static readonly DependencyProperty IconProperty = DependencyProperty.Register("Icon", typeof(Geometry), typeof(RedRoundedButton), new PropertyMetadata(null));


        public ImageSource IconSource
        {
            get => (ImageSource)GetValue(IconSourceProperty);
            set => SetValue(IconSourceProperty, value);
        }
        public static readonly DependencyProperty IconSourceProperty = DependencyProperty.Register("IconSource", typeof(ImageSource), typeof(RedRoundedButton));

        //public event RoutedEventHandler MenuButtonClicked;

        // The actual ImageSource used by the control
        public static readonly DependencyProperty ImageSourceProperty =
            DependencyProperty.Register(nameof(ImageSource), typeof(ImageSource), typeof(RedRoundedButton));

        public ImageSource ImageSource
        {
            get => (ImageSource)GetValue(ImageSourceProperty);
            set => SetValue(ImageSourceProperty, value);
        }        

        // NEW: String path for image
        public static readonly DependencyProperty ImagePathProperty =
            DependencyProperty.Register(nameof(ImagePath), typeof(string), typeof(RedRoundedButton),
                new PropertyMetadata(null, OnImagePathChanged));

        public string ImagePath
        {
            get => (string)GetValue(ImagePathProperty);
            set => SetValue(ImagePathProperty, value);
        }

        private static void OnImagePathChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = (RedRoundedButton)d;
            var path = e.NewValue as string;

            if (!string.IsNullOrEmpty(path))
            {
                try
                {
                    // Handle both relative project resources and absolute paths
                    Uri uri = path.StartsWith("pack://") || System.IO.Path.IsPathRooted(path)
                        ? new Uri(path, UriKind.Absolute)
                        : new Uri($"pack://application:,,,/{path}", UriKind.Absolute);

                    control.ImageSource = new BitmapImage(uri);
                }
                catch
                {
                    //control.ImageSource = null; // Fallback if image not found
                }
            }
            else
            {
                //control.ImageSource = null;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //MessageBox.Show("Button inside UserControl clicked!");
            MenuButtonClicked?.Invoke(this, new MenuButtonClickedEventArgs(Text, Index));
        }
        
        public event EventHandler<MenuButtonClickedEventArgs> MenuButtonClicked; 
    }
    
    
}
