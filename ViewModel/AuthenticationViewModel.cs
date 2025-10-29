using Kiosk_Application.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;

namespace Kiosk_Application.ViewModel
{
    public class AuthenticationViewModel : ViewModelBase
    {
        public AuthenticationViewModel()
        {
            //CurrentUser = new User ("Admin", "Admin", new string[] { "Administrators" } );
            //CurrentUser = new User("manish", "manish", new string[] { });
            //CurrentUser = new User { UserName = "Admin", Password = "Admin" }; //this.getRecentUser();
        }

        private bool _IsAuthenticated;
        public bool IsAuthenticated
        {
            get { return _IsAuthenticated; }
            set
            {
                if (value != _IsAuthenticated)
                {
                    _IsAuthenticated = value;
                    RaisePropertyChanged("IsAuthenticated");
                    RaisePropertyChanged("IsNotAuthenticated");
                }
            }
        }

        public bool IsNotAuthenticated
        {
            get
            {
                return !IsAuthenticated;
            }
        }

        public bool CanDoAuthenticated(object ignore)
        {
            return IsAuthenticated;
        }

        private User _CurrentUser;
        public User CurrentUser
        {
            get { return _CurrentUser; }
            set
            {
                if (value != _CurrentUser)
                {
                    _CurrentUser = value;
                    RaisePropertyChanged("CurrentUser");
                }
            }
        }       

        public void Authenticate(string username, string clearTextPassword)
        {
           // IsAuthenticated = Model.Authentication.AuthenticateUser(username, clearTextPassword);

           // if(IsAuthenticated==false)
           //     throw new UnauthorizedAccessException("Access denied. Please provide some valid credentials.");
            //InternalUserData userData = _users.FirstOrDefault(u => u.Username.Equals(username)
            //    && u.HashedPassword.Equals(CalculateHash(clearTextPassword, u.Username)));
            //if (userData == null)
            //    throw new UnauthorizedAccessException("Access denied. Please provide some valid credentials.");

            //new User(userData.Username, userData.HashedPassword, userData.Roles);
        }

        private string CalculateHash(string clearTextPassword, string salt)
        {
            // Convert the salted password to a byte array
            //byte[] saltedHashBytes = Encoding.UTF8.GetBytes(clearTextPassword + salt);
            // Use the hash algorithm to calculate the hash
            //HashAlgorithm algorithm = new SHA256Managed();
            //byte[] hash = algorithm.ComputeHash(saltedHashBytes);
            // Return the hash as a base64 encoded string to be compared to the stored password
            return "";//Convert.ToBase64String(hash);
        }

        public void LogOff()
        {
            IsAuthenticated = false;
        }        
    }
}
