using Kiosk_Application.Helpers;
using Kiosk_Application.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Kiosk_Application.ViewModel
{
    public class MainViewModel : ViewModelBase
    {
        public RelayCommand LoginCommand { get; set; }
        public RelayCommand LogoutCommand { get; set; }
        public RelayCommand MainFormControlCommand { get; set; }
        

        public AuthenticationViewModel AuthVM { get; set; }


        private FrameworkElement _SubView;
        public FrameworkElement SubView
        {
            get { return _SubView; }
            set
            {
                if (value != _SubView)
                {
                    _SubView = value;
                    RaisePropertyChanged("SubView");
                }
            }
        }

        private double _InputValue;
        public double InputValue
        {
            get { return _InputValue; }
            set
            {
                if (value != _InputValue)
                {
                    _InputValue = value;
                    RaisePropertyChanged("InputValue");
                }
            }
        }

        private string _userName;
        public string UserName
        {
            get { return this._userName; }
            set
            {
                // Implement with property changed handling for INotifyPropertyChanged
                if (!string.Equals(this._userName, value))
                {
                    this._userName = value;
                    this.RaisePropertyChanged("UserName"); // Method to raise the PropertyChanged event in your BaseViewModel class...
                }
            }
        }

        private string _status;
        public string Status
        {
            get { return _status; }
            set { _status = value; this.RaisePropertyChanged("Status"); }
        }      


        //public List<MyMenuItem> TheMenu { get; set; }

        public MainViewModel(Border Stage)
        {
           
            AuthVM = new AuthenticationViewModel();
           
            LoginCommand = new RelayCommand(DoLogin);
            LogoutCommand = new RelayCommand(DoLogout, AuthVM.CanDoAuthenticated);
            MainFormControlCommand = new RelayCommand(DoMainFormControl, CanDoMainFormControl);
            
            ApplicationController.GetInstance().SetStage(Stage);
        }

        private void DoLogin(object obj)
        {
            System.Windows.Controls.PasswordBox passwordBox = obj as System.Windows.Controls.PasswordBox;
            string clearTextPassword = passwordBox.Password;
            try
            {
                AuthVM.Authenticate(UserName, clearTextPassword);
            }            
            catch (UnauthorizedAccessException)
            {
                Status = "Login failed! Please provide some valid credentials.";
            }
            catch (Exception ex)
            {
                Status = string.Format("ERROR: {0}", ex.Message);
            }               
        }

        private bool CanDoLogout(object obj)
        {
            return AuthVM.IsAuthenticated;
        }

        private void DoLogout(object obj)
        {
            UserName = "";
            Status = "";
            AuthVM.LogOff();
        }

        private bool CanDoMainFormControl(object obj)
        {
            return AuthVM.IsAuthenticated;
        }

        private void DoMainFormControl(object obj)
        {
           // ApplicationController.GetInstance().GoToPage(Model.ApplicationPage.MainFormControl);
        }

        private bool CanDoMasterDataControl(object obj)
        {
            return AuthVM.IsAuthenticated;
        }

        private void DoMasterDataControl(object obj)
        {
           // ApplicationController.GetInstance().GoToPage(Model.ApplicationPage.MasterDataControl);
        }

        private bool CanDoAdmissionFormControl(object obj)
        {
            return AuthVM.IsAuthenticated;
        }

        private void DoAdmissionFormControl(object obj)
        {
           // ApplicationController.GetInstance().GoToPage(Model.ApplicationPage.AdmissionFormControlCommand);
        }          
    }
}
