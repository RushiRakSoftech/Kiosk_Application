using System;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media.Imaging;
using Kiosk_Application.Data;

namespace Kiosk_Application;

/// <summary>
/// Interaction logic for MainWindow.xaml
/// </summary>
public partial class MainWindow : Window
{
    public bool _allowClose;  // Only Admin can set this
    public MainWindow(int index)
    {
        //MainFrame.IsManipulationEnabled = false;
        InitializeComponent();
        // Set as window content     
        string exePath = AppDomain.CurrentDomain.BaseDirectory;
        string imagePath = System.IO.Path.Combine(exePath, "images", "Logo.png");
        if (System.IO.File.Exists(imagePath))
        {
            Logo.Source = new BitmapImage(new Uri(imagePath, UriKind.Absolute));
        } 
        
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
        else if (selected.Text.ToString() == "  Exit" || selected.Text.ToString() == "  ऐप बंद करें")
        {            
            string pwd = PasswordInputBox.Show("Please enter your admin password:", "Admin Login");

            if (!string.IsNullOrEmpty(pwd))
            {
               
            }
            else
            {
                MessageBox.Show("Cancelled or empty password.");
            }            
            if (DatabaseHelper.AuthenticateUser("Admin", pwd))
            {
                _allowClose = true;
                Application.Current.Shutdown();
            }
            
        }
        else
        {
            MainFrame.Navigate(selected.Navlink);
        }

    }

    private void BackButton_Click(object sender, RoutedEventArgs e)
    {
        // Open ManuWindow
        Menu main = new Menu();
        main.Show();
        this.Close();
    }

    private void HomeButton_Click(object sender, RoutedEventArgs e)
    {
        //Open WelcomeWindow
        WelcomeWindow welcomeWindow = new WelcomeWindow();
        welcomeWindow.Show();
        this.Close();
    }

}