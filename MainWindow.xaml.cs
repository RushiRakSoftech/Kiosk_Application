using System; 
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;
using System.Windows.Media.Animation;

namespace Kiosk_Application;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public bool _allowClose;  // Only Admin can set this
    public MainWindow(int index)
    {
        InitializeComponent();
        // Set as window content        
        NavigateToPage("/Pages/Aboutus.xaml");
        sidebar.SelectedIndex = index;
        _allowClose = false; 
    }

    private void NavigateToPage(string navLink)
    {
        MainFrame.Source = new Uri(navLink, UriKind.Relative);
    }


    private void sidebar_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        //var selected = ((MainWindow)System.Windows.Application.Current.MainWindow).sidebar.SelectedItem as NavButton;
        var selected = sidebar.SelectedItem as NavButton;

        // NavigateToPage(selected.Navlink);
        if (selected.Text.ToString() == "Home")
        {
            WelcomeWindow mainWin = new WelcomeWindow();
            mainWin.Show();
            this.Close();
        }
        else if (selected.Text.ToString() == "Exit")
        {
            var username = Microsoft.VisualBasic.Interaction.InputBox("Enter Username:", "Admin Access");
            var password = Microsoft.VisualBasic.Interaction.InputBox("Enter Password:", "Admin Access");
            //Microsoft.VisualBasic.Interaction.InputBox("Enter Admin Password:", "Admin Access");
            // if (Kiosk_Application.Helpers.AuthHelper.ValidateAdmin(username, password))
            if (Model.Authentication.AuthenticateUser(username, password))
            {
                _allowClose = true;
                Application.Current.Shutdown();
            }
            else
            {
                MessageBox.Show("Invalid credentials!", "Access Denied", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            }
            else
            {
                MainFrame.Navigate(selected.Navlink);
            }

    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        // Open MainWindow
        Menu main = new Menu();
        main.Show();
        this.Close();
    }

}