using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Kiosk_Application
{
    public partial class SideMenuButton : UserControl
    {
        public static readonly DependencyProperty TextProperty =
            DependencyProperty.Register("Text", typeof(string), typeof(SideMenuButton));

        public static readonly DependencyProperty IconProperty =
            DependencyProperty.Register("Icon", typeof(string), typeof(SideMenuButton));

        public static readonly DependencyProperty IsSelectedProperty =
            DependencyProperty.Register("IsSelected", typeof(bool), typeof(SideMenuButton), new PropertyMetadata(false, OnSelectionChanged));

        public string Text
        {
            get => (string)GetValue(TextProperty);
            set => SetValue(TextProperty, value);
        }

        public string Icon
        {
            get => (string)GetValue(IconProperty);
            set => SetValue(IconProperty, value);
        }

        public bool IsSelected
        {
            get => (bool)GetValue(IsSelectedProperty);
            set => SetValue(IsSelectedProperty, value);
        }

        public Brush BackgroundColor => IsSelected ? Brushes.DarkRed : Brushes.White;
        public Brush ForegroundColor => IsSelected ? Brushes.White : Brushes.DarkRed;

        private static void OnSelectionChanged(DependencyObject d, DependencyPropertyChangedEventArgs e)
        {
            var control = d as SideMenuButton;
            control?.UpdateLayout();
        }

        public event RoutedEventHandler SideMenuButtonClicked;

        private void SideMenuButton_Click(object sender, RoutedEventArgs e)
        {
            // Raise the event when the button is clicked
            SideMenuButtonClicked?.Invoke(this, e);
        }

        public SideMenuButton()
        {
            InitializeComponent();
        }
    }
}