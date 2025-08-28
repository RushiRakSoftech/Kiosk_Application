using System;
using System.Configuration;
using System.Collections.Generic; 
using System.Data;
using Microsoft.Data.SqlClient;
using System.Data.SqlClient;
using Kiosk_Application.Model;

namespace Kiosk_Application.Data
{
    public static class DatabaseHelper
    {
        private static string _connectionString = ConfigurationManager.ConnectionStrings["DefaultConnection"].ConnectionString;


        /// <summary>
        /// Firequery query on database using connection string provided by the devloper.
        /// </summary>   
        /// <param name="query"></param>
        /// <returns>Void</returns>
        public static void UseExecuteNonQuery(string query)
        {         
            SqlConnection _conn = new SqlConnection(_connectionString);                        
            _conn.Open();
            SqlCommand _query = new SqlCommand(query, _conn);
            _query.ExecuteNonQuery();
            _conn.Close();                        
        }

        /// <summary>
        /// Firequery query on database using connection object provided by the devloper.
        ///<para >Add sqltransaction to query.transaction</para>    
        /// </summary>
        /// <param name="query"></param>
        /// <param name="MyWatch"></param>
        /// <returns>Void</returns>
        public static void UseExecuteNonQuery(string query, SqlTransaction MyWatch)
        {
            SqlConnection _conn = new SqlConnection(_connectionString);
            _conn.Open();
            SqlCommand _query = new SqlCommand(query, _conn);
            _query.Transaction = MyWatch;
            _query.ExecuteNonQuery(); 
            _conn.Close();         
        }

        /// <summary>
        ///Returns Object requested by devloper. 
        /// </summary>
        /// <param name="query"></param>
        /// <returns>Object</returns>
        public static object UseExecuteScaler(string query)
        {         
            SqlConnection _conn = new SqlConnection(_connectionString);            
            _conn.Open();
            SqlCommand _query = new SqlCommand(query, _conn);
            object result = _query.ExecuteScalar();
            _conn.Close();            
            return result;                        
        }

        /// <summary>
        /// Use this method to single row from database(uses sqltransaction object to add query in begintransaction).
        /// </summary>
        /// <param name="query"></param>
        /// <param name="MyWatch"></param>
        /// <returns>Object</returns>
        public static object UseExecuteScaler(string query,SqlTransaction MyWatch)
        {     
            SqlConnection _conn = new SqlConnection(_connectionString);            
            _conn.Open();       
            SqlCommand _query = new SqlCommand(query,_conn);
            _query.Transaction = MyWatch;
            object result = _query.ExecuteScalar();
            _conn.Close();               
            return result;
        }

         /// <summary>
        /// Returns SqlDataReader requested by devloper. 
        /// </summary>
        /// <param name="query"></param>
        /// <returns>SqlDataReader</returns>
        public static SqlDataReader UseExecuteReader(string query)
        {            
            SqlConnection _conn = new SqlConnection(_connectionString);            
            _conn.Open();
            SqlCommand _query = new SqlCommand(query, _conn);
            SqlDataReader result = _query.ExecuteReader(CommandBehavior.CloseConnection);
           // command.ExecuteReader(CommandBehavior.CloseConnection); 
            // _conn.Close();                    
            return result;                       
        }

        /// <summary>
        ///By adding query to sqltransaction returns SqlDataReader requested by devloper. 
        /// </summary>
        /// <param name="query"></param>
        /// <param name="MyWatch"></param>
        /// <returns></returns>
        public static SqlDataReader UseExecuteReader(string query, SqlTransaction MyWatch)
        {   
            SqlConnection _conn = new SqlConnection(_connectionString);            
            _conn.Open();
            SqlCommand _query = new SqlCommand(query,_conn);
            _query.Transaction = MyWatch;
            SqlDataReader result = _query.ExecuteReader();
             _conn.Close();  
            return result;
        }

        /// <summary>
        ///Returns DataTable returned from database. 
        /// </summary>
        /// <param name="query"></param>
        /// <returns>DataTable</returns>
        public static DataTable UseExecuteAdaptor(string query)
        {
            SqlConnection _conn = new SqlConnection(_connectionString);            
            _conn.Open();
            DataTable MyDataTable = new DataTable();          
            SqlDataAdapter MyDataAdpt = new SqlDataAdapter(query, _conn);            
            MyDataAdpt.Fill(MyDataTable);
            _conn.Close();
            return MyDataTable;
        }

        public static DataTable ExecuteQuery(string query, SqlParameter[] parameters = null)
        {
            DataTable dt = new DataTable();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(dt);
            }
            return dt;
        }

        public static int ExecuteNonQuery(string query, SqlParameter[] parameters = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(query, conn))
            {
                if (parameters != null)
                    cmd.Parameters.AddRange(parameters);

                conn.Open();
                return cmd.ExecuteNonQuery();
            }
        }

        public static void InsertGuestHouse(GuestHouse guestHouse)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO GuestHouses
                    (Name, Type, Beds, Balconies, IsGatedCommunity, SinceYear, Description, AvailableFrom, Status, ImageUrl)
                    VALUES (@Name, @Type, @Beds, @Balconies, @IsGatedCommunity, @SinceYear, @Description, @AvailableFrom, @Status, @ImageUrl)";

                cmd.Parameters.AddWithValue("@Name", guestHouse.Name);
                cmd.Parameters.AddWithValue("@Type", guestHouse.Type ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Beds", guestHouse.Beds);
                cmd.Parameters.AddWithValue("@Balconies", guestHouse.Balconies);
                cmd.Parameters.AddWithValue("@IsGatedCommunity", guestHouse.IsGatedCommunity);
                cmd.Parameters.AddWithValue("@SinceYear", guestHouse.SinceYear ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Description", guestHouse.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AvailableFrom", guestHouse.AvailableFrom ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", guestHouse.Status ?? "Vacant");
                cmd.Parameters.AddWithValue("@ImageUrl", guestHouse.ImageUrl ?? (object)DBNull.Value);

                cmd.ExecuteNonQuery();
            }
        }
        public static void InsertReservation(Model.Reservation reservation)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Reservations 
                    (GuestHouseName, FullName, Rank, Mobile, Email, CheckIn, CheckOut, CreatedAt)
                    VALUES (@GuestHouseName, @FullName, @Rank, @Mobile, @Email, @CheckIn, @CheckOut, @CreatedAt)";

                cmd.Parameters.AddWithValue("@GuestHouseName", reservation.GuestHouseName);
                cmd.Parameters.AddWithValue("@FullName", reservation.FullName);
                cmd.Parameters.AddWithValue("@Rank", reservation.Rank);
                cmd.Parameters.AddWithValue("@Mobile", reservation.Mobile);
                cmd.Parameters.AddWithValue("@Email", reservation.Email);
                cmd.Parameters.AddWithValue("@CheckIn", reservation.CheckIn);
                cmd.Parameters.AddWithValue("@CheckOut", reservation.CheckOut);
                cmd.Parameters.AddWithValue("@CreatedAt", reservation.CreatedAt);

                cmd.ExecuteNonQuery();
            }
        }
        public static List<GuestHouse> GetGuestHouses()
        {
            var list = new List<GuestHouse>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM GuestHouses", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new GuestHouse
                    {
                        Id = (int)reader["Id"],
                        Name = reader["Name"].ToString(),
                        Type = reader["Type"].ToString(),
                        Beds = (int)reader["Beds"],
                        Balconies = (int)reader["Balconies"],
                        IsGatedCommunity = (bool)reader["IsGatedCommunity"],
                        SinceYear = reader["SinceYear"] as int?,
                        Description = reader["Description"].ToString(),
                        AvailableFrom = reader["AvailableFrom"] as DateTime?,
                        Status = reader["Status"].ToString(),
                        ImageUrl = reader["ImageUrl"].ToString(),
                        // Build amenities array from columns
                        Amenities = new[]
                        {
                            $"{reader["Beds"]} Beds",
                            (reader["IsGatedCommunity"] is bool gated && gated) ? "Gated Community" : "Non-Gated",
                            $"{reader["Balconies"]} Balcony",
                            reader["SinceYear"] != DBNull.Value ? $"Since {reader["SinceYear"]}" : "Year N/A"
                        }
                    });
                }
            }
            return list;
        }
        public static void InsertPermission(Permission _permissions)
        {
            using (var conn = new SqlConnection(_connectionString))
            {               
                conn.Open();

                string sql = "INSERT INTO Permissions (PermissionName, Description) VALUES (@Name, @Desc)";
                using var cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@Name", _permissions.PermissionName);
                cmd.Parameters.AddWithValue("@Desc", (object)_permissions.Description ?? DBNull.Value);
                cmd.ExecuteNonQuery();
            }
        }

    }
}