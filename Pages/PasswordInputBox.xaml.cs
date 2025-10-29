using Kiosk_Application.Helpers;
using System;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Threading.Tasks;
using System.Windows;

namespace Kiosk_Application
{
    public partial class PasswordInputBox : Window
    {

        private static KeyBoardHelper _keyBoardHelper = new KeyBoardHelper();

        public string EnteredPassword { get; private set; }

        // 🔹 Constructor (private so it's only created via Show)
        private PasswordInputBox(string message, string title)
        {
            InitializeComponent();
            _keyBoardHelper.CloseTouchKeyboard();
            lblMessage.Text = message;
            this.Title = title;
        }

        // 🔹 OK button
        private void Ok_Click(object sender, RoutedEventArgs e)
        {
           _keyBoardHelper.CloseTouchKeyboard();
            EnteredPassword = passwordBox.Password;
            DialogResult = true;
            Close();
        }

        // 🔹 Cancel button
        private void Cancel_Click(object sender, RoutedEventArgs e)
        {
            _keyBoardHelper.CloseTouchKeyboard();
            EnteredPassword = string.Empty;
            DialogResult = false;
            Close();
        }

        // 🔹 Static helper method (like InputBox)
        public static string Show(string message, string title = "Password Required")
        {
            var dialog = new PasswordInputBox(message, title);
            bool? result = dialog.ShowDialog();
            return result == true ? dialog.EnteredPassword : string.Empty;
        }

        private void passwordBox_GotFocus(object sender, RoutedEventArgs e)
        {
            _keyBoardHelper.ShowTouchKeyboard();
        }
    }
}