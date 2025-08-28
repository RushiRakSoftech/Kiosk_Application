using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;

namespace Kiosk_Application.Model
{
    public class User
    {
        public User(string username, string passwrod, string[] roles)
        {
            UserName = username;
            Password = passwrod;
            Roles = roles;
        }
        public string UserName { get; set; }
        public string Password { get; set; }
        public string[] Roles  { get; set;}
    }
}
