using System;
using System.Collections.Generic;
using System.Data;
using Microsoft.Data.SqlClient;
using System.Linq;
using System.Text;

namespace Kiosk_Application.Model
{
    public class Authentication
    {       
        //static SqlConnection con;
        private static SqlConnection connection = new SqlConnection();
        private static SqlCommand command = new SqlCommand();
        private static SqlDataAdapter adapter = new SqlDataAdapter();

        public static bool AuthenticateUser(string UserName, string Password)
        {
            //return true; // Do authentication against database, web service, whatever            
            connection = new SqlConnection();
            //connection.ConnectionString = @"Provider=Microsoft.ACE.OLEDB.12.0;Data source=" + AppDomain.CurrentDomain.BaseDirectory + "DBFile\\KarateTraining.accdb" + ";Jet OLEDB:Database Password=Access@2017";
             connection.ConnectionString= "Server=LAPTOP-AEOVSLPM\\MSSQLSERVERDB;Database=kiosk;User Id=sa;Password=SQL@2021;Encrypt=True;TrustServerCertificate=True;";
            SqlCommand cmd = new SqlCommand();
            SqlDataReader reader;
            if (connection.State != ConnectionState.Open)
                connection.Open();
            cmd.Connection = connection;
            cmd.CommandText = "Select UserName, PasswordHash from [Users] where UserName='" + UserName + "' and PasswordHash ='" + Password + "'";
            reader = cmd.ExecuteReader();
            if (reader.Read())
                return true;
            else
                return false;
        }
    }
}

