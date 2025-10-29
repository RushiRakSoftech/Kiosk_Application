using Kiosk_Application.Admin;
using Kiosk_Application.Model;
using Microsoft.Data.SqlClient;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Security.Cryptography;
using System.Text;
using System.Windows.Documents;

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
            Object result = _query.ExecuteScalar();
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
            SqlCommand _query = new SqlCommand(query, _conn);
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
                    (QuarterNo, Type, Beds, Balconies, IsGatedCommunity, Description, Status, ImageUrl, Area, RankType)
                    VALUES (@QuarterNo, @Type, @Beds, @Balconies, @IsGatedCommunity, @Description, @Status, @ImageUrl, @AreaName, @RankType)";

                cmd.Parameters.AddWithValue("@QuarterNo", guestHouse.QuarterNo);
                cmd.Parameters.AddWithValue("@Type", guestHouse.Type ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Beds", guestHouse.Beds);
                cmd.Parameters.AddWithValue("@Balconies", guestHouse.Balconies);
                cmd.Parameters.AddWithValue("@IsGatedCommunity", guestHouse.IsGatedCommunity);
                cmd.Parameters.AddWithValue("@Description", guestHouse.Description ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@Status", guestHouse.Status ?? "Vacant");
                cmd.Parameters.AddWithValue("@ImageUrl", guestHouse.ImageUrl ?? (object)DBNull.Value);
                cmd.Parameters.AddWithValue("@AreaName", guestHouse.Area);
                cmd.Parameters.AddWithValue("@RankType", guestHouse.RankType);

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
                    (GuestHouseName, FullName, Rank, Unit,CreatedAt, GuestHouseId,ReservationStatus)
                    VALUES (@GuestHouseName, @FullName, @Rank, @Unit, @CreatedAt, @GuestHouseId,@ReservationStatus)";

                cmd.Parameters.AddWithValue("@GuestHouseName", reservation.GuestHouseName);
                cmd.Parameters.AddWithValue("@FullName", reservation.FullName);
                cmd.Parameters.AddWithValue("@Rank", reservation.Rank);
                cmd.Parameters.AddWithValue("@Unit", reservation.Unit);
                //cmd.Parameters.AddWithValue("@Mobile", reservation.Mobile);
                //cmd.Parameters.AddWithValue("@Email", reservation.Email);
                //cmd.Parameters.AddWithValue("@CheckIn", reservation.CheckIn);
                //cmd.Parameters.AddWithValue("@CheckOut", reservation.CheckOut);
                cmd.Parameters.AddWithValue("@CreatedAt", reservation.CreatedAt);
                cmd.Parameters.AddWithValue("@GuestHouseId", reservation.Id);
                cmd.Parameters.AddWithValue("@ReservationStatus", reservation.ReservationStatus);
                cmd.ExecuteNonQuery();

                var cmd1 = conn.CreateCommand();
                cmd1.CommandText = @"UPDATE GuestHouses 
                                    SET Status ='Selected'
                                    WHERE Id = @Id";
                cmd1.Parameters.AddWithValue("@Id", reservation.Id);
                cmd1.ExecuteNonQuery();
            }
        }
        public static void UpdateReservation(Model.Reservation reservation)
        {
            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();

                var cmd = conn.CreateCommand();
                cmd.CommandText = @"UPDATE Reservations 
                                    SET ReservationStatus = @ReservationStatus
                                    WHERE Id = @Id";  // Use your primary key here
                cmd.Parameters.AddWithValue("@ReservationStatus", reservation.ReservationStatus);
                cmd.Parameters.AddWithValue("@Id", reservation.Id);
                cmd.ExecuteNonQuery();

                if (reservation.ReservationStatus == "Approved")
                {
                    var cmd1 = conn.CreateCommand();
                    cmd1.CommandText = @"UPDATE GuestHouses 
                                    SET Status ='Occupied',
                                            Rank = @Rank,
                                            Occupant = @OccupantName,
                                            AllottedDate = GETDATE(),
                                            Unit = @Unit
                                    WHERE Id = @Id";
                    cmd1.Parameters.AddWithValue("@Id", reservation.GuestHouseId);
                    cmd1.Parameters.AddWithValue("@Rank", reservation.Rank);
                    cmd1.Parameters.AddWithValue("@OccupantName", reservation.FullName);
                    cmd1.Parameters.AddWithValue("@Unit", reservation.Unit);
                    cmd1.ExecuteNonQuery();
                }
                else
                {
                    var cmd1 = conn.CreateCommand();
                    cmd1.CommandText = @"UPDATE GuestHouses 
                                    SET Status ='Vacant'
                                    WHERE Id = @Id";
                    cmd1.Parameters.AddWithValue("@Id", reservation.GuestHouseId);
                    cmd1.ExecuteNonQuery();
                }

            }

        }
        public static List<GuestHouse> GetAllGuestHouses()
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
                        QuarterNo = reader["QuarterNo"].ToString(),
                        Type = reader["Type"].ToString(),
                        Beds = (int)reader["Beds"],
                        Balconies = (int)reader["Balconies"],
                        IsGatedCommunity = (bool)reader["IsGatedCommunity"],
                        Description = reader["Description"].ToString(),
                        Status = reader["Status"].ToString(),
                        Images = reader["ImageUrl"].ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries),
                        ImageUrl = reader["ImageUrl"].ToString(),
                        Rank = reader["Rank"].ToString(),
                        Area = reader["Area"].ToString(),
                        Occupant = reader["Occupant"].ToString(),
                        Unit = reader["Unit"].ToString(),
                        RankType = reader["RankType"].ToString(),
                        // Build amenities array from columns
                        Amenities = new[]
                        {
                            $"{reader["Beds"]} Beds",
                            (reader["IsGatedCommunity"] is bool gated && gated) ? "Gated Community" : "Non-Gated",
                            $"{reader["Balconies"]} Balcony",
                            //reader["SinceYear"] != DBNull.Value ? $"Since {reader["SinceYear"]}" : "Year N/A"
                        }
                    });
                }
            }
            return list;
        }
        //public static List<GuestHouse> GetGuestHouses(string GuestType, string rank)
        //{
        //    var list = new List<GuestHouse>();

        //    using (var conn = new SqlConnection(_connectionString))
        //    {
        //        conn.Open();
        //        //var cmd = new SqlCommand("SELECT * FROM GuestHouses Where GuestType='" + GuestType + "'", conn);
        //        var cmd = new SqlCommand("SELECT * FROM GuestHouses Where GuestType='" + GuestType + "' and EXISTS (SELECT 1 FROM   STRING_SPLIT(RankNames, ',') WHERE  value = '" + rank + "')", conn);
        //        var reader = cmd.ExecuteReader();

        //        while (reader.Read())
        //        {
        //            list.Add(new GuestHouse
        //            {
        //                Id = (int)reader["Id"],
        //                Name = reader["Name"].ToString(),
        //                Type = reader["Type"].ToString(),
        //                Beds = (int)reader["Beds"],
        //                Balconies = (int)reader["Balconies"],
        //                IsGatedCommunity = (bool)reader["IsGatedCommunity"],
        //                SinceYear = reader["SinceYear"] as int?,
        //                Description = reader["Description"].ToString(),
        //                AvailableFrom = reader["AvailableFrom"] as DateTime?,
        //                Status = reader["Status"].ToString(),
        //                Images = reader["ImageUrl"].ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries),
        //                ImageUrl = reader["ImageUrl"].ToString(),
        //                GuestType = reader["GuestType"].ToString(),
        //                RankName = reader["RankNames"].ToString(),
        //                // Build amenities array from columns
        //                Amenities = new[]
        //                {
        //                    $"{reader["Beds"]} Beds",
        //                    (reader["IsGatedCommunity"] is bool gated && gated) ? "Gated Community" : "Non-Gated",
        //                    $"{reader["Balconies"]} Balcony",
        //                    reader["SinceYear"] != DBNull.Value ? $"Since {reader["SinceYear"]}" : "Year N/A"
        //                }
        //            });
        //        }
        //    }
        //    return list;
        //}

        public static List<GuestHouse> GetGuestHouses(string rank, string area)
        {
            var list = new List<GuestHouse>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    // Simplest possible query - just get all records and filter in C#
                    var cmd = new SqlCommand("SELECT * FROM GuestHouses WHERE RankNames=@RankName and Area=@AreaName", conn);
                    cmd.Parameters.AddWithValue("@RankName", rank);
                    cmd.Parameters.AddWithValue("@AreaName", area);

                    var reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        // Get the rank names and areas from database
                        string rankNames = reader["RankNames"]?.ToString() ?? "";
                        string areaName = reader["Area"]?.ToString() ?? "";

                        // Filter by rank in C# instead of SQL
                        if (string.IsNullOrEmpty(rank) || rankNames.Contains(rank))
                        {
                            if(string.IsNullOrEmpty(areaName) ||areaName.Contains(area))
                            {
                                list.Add(new GuestHouse
                                {
                                    Id = (int)reader["Id"],
                                    QuarterNo = reader["QuarterNo"].ToString(),
                                    Type = reader["Type"].ToString(),
                                    Beds = (int)reader["Beds"],
                                    Balconies = (int)reader["Balconies"],
                                    IsGatedCommunity = (bool)reader["IsGatedCommunity"],
                                    Description = reader["Description"].ToString(),
                                    Status = reader["Status"].ToString(),
                                    Images = reader["ImageUrl"].ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries),
                                    ImageUrl = reader["ImageUrl"].ToString(),
                                    Rank = rankNames,
                                    Area = areaName,
                                    // Build amenities array from columns
                                    Amenities = new[]
                                     {
                                        $"{reader["Beds"]} Beds",
                                        (reader["IsGatedCommunity"] is bool gated && gated) ? "Gated Community" : "Non-Gated",
                                        $"{reader["Balconies"]} Balcony",
                                    }
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error and return empty list
                System.Diagnostics.Debug.WriteLine($"GetGuestHouses error: {ex.Message}");
                return new List<GuestHouse>();
            }
            return list;
        }

        public static List<Reservation> GetAllReservation()
        {
            var list = new List<Reservation>();

            using (var conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                var cmd = new SqlCommand("SELECT * FROM Reservations", conn);
                var reader = cmd.ExecuteReader();

                while (reader.Read())
                {
                    list.Add(new Reservation
                    {
                        Id = (int)reader["Id"],
                        GuestHouseName = reader["GuestHouseName"].ToString(),
                        FullName = reader["FullName"].ToString(),
                        Rank = reader["Rank"].ToString(),
                        Unit = reader["Unit"].ToString(),
                        //Mobile = reader["Mobile"].ToString(),
                        //Email = reader["Email"].ToString(),
                        //CheckIn = reader["CheckIn"] as DateTime?,
                        //CheckOut = reader["CheckOut"] as DateTime?,
                        ReservationStatus = reader["ReservationStatus"].ToString(),
                        GuestHouseId = (int)reader["GuestHouseId"],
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
        public static bool AuthenticateUser(string UserName, string Password)
        {
            SqlConnection _conn = new SqlConnection(_connectionString);
            _conn.Open();
            SqlCommand cmd = new SqlCommand();
            SqlDataReader reader;
            cmd.Connection = _conn;
            cmd.CommandText = "Select UserName, PasswordHash from [Users] where UserName='" + UserName + "' and PasswordHash ='" + ComputeSha256Hash(Password) + "'";
            reader = cmd.ExecuteReader();
            if (reader.Read())
                return true;
            else
                return false;
        }
        private static string ComputeSha256Hash(string rawData)
        {
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(rawData));
                StringBuilder builder = new StringBuilder();
                foreach (var b in bytes)
                    builder.Append(b.ToString("x2"));
                return builder.ToString();
            }
        }
        public static bool UserNameExists(string userName, int? excludeUserId = null)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                string sql = "SELECT COUNT(*) FROM Users WHERE UserName = @UserName";

                // If excludeUserId is provided, skip that record (for updates)
                if (excludeUserId.HasValue)
                {
                    sql += " AND UserId <> @UserId";
                }

                SqlCommand cmd = new SqlCommand(sql, conn);
                cmd.Parameters.AddWithValue("@UserName", userName);

                if (excludeUserId.HasValue)
                    cmd.Parameters.AddWithValue("@UserId", excludeUserId.Value);

                int count = (int)cmd.ExecuteScalar();
                return count > 0;
            }
        }
        public static string CreateUser(User user)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();
                try
                {
                    if (string.Equals(user.UserName, "Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        return "The Admin user cannot be updated.";
                    }
                    if (UserNameExists(user.UserName))
                        return "Username already exists!";
                    // Insert user
                    string sqlUser = @"INSERT INTO Users (UserName, PasswordHash, FullName, Email, PhoneNumber,Role, CreatedAt)
                                       VALUES (@Username, @PasswordHash, @FullName, @Email, @Phone,@Role, GETDATE());
                                       SELECT SCOPE_IDENTITY();";

                    SqlCommand cmdUser = new SqlCommand(sqlUser, conn, tx);
                    cmdUser.Parameters.AddWithValue("@UserName", user.UserName);
                    //cmdUser.Parameters.AddWithValue("@PasswordHash", password); // Hash here!
                    cmdUser.Parameters.AddWithValue("@PasswordHash", ComputeSha256Hash(user.Password)); // Hash here!
                    cmdUser.Parameters.AddWithValue("@FullName", user.FullName);
                    cmdUser.Parameters.AddWithValue("@Email", user.Email);
                    cmdUser.Parameters.AddWithValue("@Phone", user.PhoneNumber);
                    cmdUser.Parameters.AddWithValue("@Role", user.Role);

                    int userId = Convert.ToInt32(cmdUser.ExecuteScalar());

                    // Assign role
                    string sqlRole = @"INSERT INTO UserRoles (UserId, RoleId) VALUES (@UserId, @RoleId)";
                    SqlCommand cmdRole = new SqlCommand(sqlRole, conn, tx);
                    cmdRole.Parameters.AddWithValue("@UserId", userId);
                    cmdRole.Parameters.AddWithValue("@RoleId", user.RoleId);
                    cmdRole.ExecuteNonQuery();
                    tx.Commit();
                    return "Success";
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    return ex.Message;
                }
            }
        }
        public static string UpdateUser(User user)
        {
            using (SqlConnection conn = new SqlConnection(_connectionString))
            {
                conn.Open();
                SqlTransaction tx = conn.BeginTransaction();

                try
                {
                    if (UserNameExists(user.UserName, user.UserId))
                        return "Username already exists!";
                    // Update Users table
                    string sqlUser = @"UPDATE Users 
                                    SET UserName = @UserName,
                                        FullName = @FullName,
                                        Email = @Email,
                                        PhoneNumber = @Phone,
                                        Role = @Role,
                                        PasswordHash = @PasswordHash
                                    WHERE UserId = @UserId";

                    SqlCommand cmdUser = new SqlCommand(sqlUser, conn, tx);
                    cmdUser.Parameters.AddWithValue("@UserId", user.UserId);
                    cmdUser.Parameters.AddWithValue("@UserName", user.UserName);
                    cmdUser.Parameters.AddWithValue("@FullName", user.FullName);
                    cmdUser.Parameters.AddWithValue("@Email", user.Email);
                    cmdUser.Parameters.AddWithValue("@Phone", user.PhoneNumber);
                    cmdUser.Parameters.AddWithValue("@Role", user.Role);

                    // If password is provided, update hash; if null/empty, keep old one
                    if (!string.IsNullOrEmpty(user.Password))
                        cmdUser.Parameters.AddWithValue("@PasswordHash", ComputeSha256Hash(user.Password));
                    else
                        cmdUser.Parameters.AddWithValue("@PasswordHash", DBNull.Value); // or skip if you prefer

                    cmdUser.ExecuteNonQuery();

                    // Update UserRoles table
                    string sqlDeleteRole = @"DELETE FROM UserRoles WHERE UserId = @UserId";
                    SqlCommand cmdDeleteRole = new SqlCommand(sqlDeleteRole, conn, tx);
                    cmdDeleteRole.Parameters.AddWithValue("@UserId", user.UserId);
                    cmdDeleteRole.ExecuteNonQuery();

                    string sqlRole = @"INSERT INTO UserRoles (UserId, RoleId) VALUES (@UserId, @RoleId)";
                    SqlCommand cmdRole = new SqlCommand(sqlRole, conn, tx);
                    cmdRole.Parameters.AddWithValue("@UserId", user.UserId);
                    cmdRole.Parameters.AddWithValue("@RoleId", user.RoleId);
                    cmdRole.ExecuteNonQuery();

                    tx.Commit();
                    return "Success";
                }
                catch (Exception ex)
                {
                    tx.Rollback();
                    return ex.Message;
                }
            }
        }
        public static List<User> GetUsers()
        {
            var users = new List<User>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(@"SELECT u.UserId, u.UserName, u.FullName, u.Email,u.PhoneNumber, ISNULL(r.RoleName, 'No Role') AS Role,r.RoleId 
                             FROM Users u
                             LEFT JOIN UserRoles ur ON u.UserId = ur.UserId
                             LEFT JOIN Roles r ON ur.RoleId = r.RoleId", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            UserId = (int)reader["UserId"],
                            UserName = reader["Username"].ToString(),
                            FullName = reader["FullName"].ToString(),
                            Email = reader["Email"].ToString(),
                            PhoneNumber = reader["PhoneNumber"].ToString(),
                            Role = reader["Role"].ToString(),
                            RoleId = (int)reader["RoleId"]
                        });
                    }
                }
            }
            return users;
        }
        public static List<Role> GetRoles()
        {
            var roles = new List<Role>();
            using (SqlConnection conn = new SqlConnection(_connectionString))
            using (SqlCommand cmd = new SqlCommand(@"SELECT RoleId, RoleName FROM Roles", conn))
            {
                conn.Open();
                using (SqlDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        roles.Add(new Role
                        {
                            RoleId = (int)reader["RoleId"],
                            RoleName = reader["RoleName"].ToString(),

                        });
                    }
                }
            }
            return roles;
        }
        public static List<Ranks> GetRanks()
        {
            var ranks = new List<Ranks>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // Try the full query first (for newer SQL Server versions)
                    string query = @"SELECT RankId, RankName, Description, CreatedAt FROM Ranks";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                ranks.Add(new Ranks
                                {
                                    RankId = reader["RankId"] != DBNull.Value ? (int)reader["RankId"] : 0,
                                    RankName = reader["RankName"]?.ToString() ?? string.Empty,
                                    Description = reader["Description"]?.ToString() ?? string.Empty,
                                    CreatedAT = reader["CreatedAt"] != DBNull.Value ? (DateTime)reader["CreatedAt"] : DateTime.MinValue
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback: Try with minimal columns for older SQL Server versions
                try
                {
                    ranks.Clear();
                    using (SqlConnection conn = new SqlConnection(_connectionString))
                    {
                        conn.Open();
                        string fallbackQuery = @"SELECT RankId, RankName FROM Ranks";
                        using (SqlCommand cmd = new SqlCommand(fallbackQuery, conn))
                        {
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    ranks.Add(new Ranks
                                    {
                                        RankId = reader["RankId"] != DBNull.Value ? (int)reader["RankId"] : 0,
                                        RankName = reader["RankName"]?.ToString() ?? string.Empty,
                                        Description = string.Empty, // Default value
                                        CreatedAT = DateTime.MinValue // Default value
                                    });
                                }
                            }
                        }
                    }
                }
                catch (Exception fallbackEx)
                {
                    // Log the error and return empty list
                    System.Diagnostics.Debug.WriteLine($"GetRanks failed: {fallbackEx.Message}");
                    return new List<Ranks>();
                }
            }
            return ranks;
        }

        public static List<Area> GetAreas()
        {
            var areas = new List<Area>();
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();

                    // Try the full query first (for newer SQL Server versions)
                    string query = @"SELECT AreakId, AreaName, CreatedAt FROM Areas";
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            while (reader.Read())
                            {
                                areas.Add(new Area
                                {
                                    AreaId = reader["AreaId"] != DBNull.Value ? (int)reader["AreaId"] : 0,
                                    AreaName = reader["AreaName"]?.ToString() ?? string.Empty,
                                    CreatedAt = reader["CreatedAt"] != DBNull.Value ? (DateTime)reader["CreatedAt"] : DateTime.MinValue
                                });
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Fallback: Try with minimal columns for older SQL Server versions
                try
                {
                    areas.Clear();
                    using (SqlConnection conn = new SqlConnection(_connectionString))
                    {
                        conn.Open();
                        string fallbackQuery = @"SELECT AreaId, AreaName FROM Areas";
                        using (SqlCommand cmd = new SqlCommand(fallbackQuery, conn))
                        {
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    areas.Add(new Area
                                    {
                                        AreaId = reader["AreaId"] != DBNull.Value ? (int)reader["AreaId"] : 0,
                                        AreaName = reader["AreaName"]?.ToString() ?? string.Empty,
                                        CreatedAt = DateTime.MinValue // Default value
                                    });
                                }
                            }
                        }
                    }
                }
                catch (Exception fallbackEx)
                {
                    // Log the error and return empty list
                    System.Diagnostics.Debug.WriteLine($"GetAreas failed: {fallbackEx.Message}");
                    return new List<Area>();
                }
            }
            return areas;
        }

        public static string DeleteUser(int userIdToDelete, string userName, int currentUserId)
        {
            try
            {
                using (SqlConnection conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    if (string.Equals(userName, "Admin", StringComparison.OrdinalIgnoreCase))
                    {
                        return "The Admin user cannot be deleted.";
                    }
                    // 1. Check current user's role
                    string roleQuery = "SELECT Role FROM Users WHERE UserId = @CurrentUserId";
                    using (SqlCommand roleCmd = new SqlCommand(roleQuery, conn))
                    {
                        roleCmd.Parameters.AddWithValue("@CurrentUserId", currentUserId);
                        var role = roleCmd.ExecuteScalar()?.ToString();

                        if (role != "Administrator")
                        {
                            return "Only Admins can delete users.";
                        }
                    }

                    // 2. Prevent admin from deleting themselves
                    if (userIdToDelete == currentUserId)
                    {
                        return "Admin cannot delete their own account.";
                    }

                    using (SqlCommand cmdRole = new SqlCommand("DELETE FROM UserRoles WHERE UserId = @UserId", conn))
                    {
                        cmdRole.Parameters.AddWithValue("@UserId", userIdToDelete);
                        cmdRole.ExecuteNonQuery();
                    }

                    // 3. Delete user
                    string deleteQuery = "DELETE FROM Users WHERE UserId = @UserId";
                    using (SqlCommand cmd = new SqlCommand(deleteQuery, conn))
                    {
                        cmd.Parameters.AddWithValue("@UserId", userIdToDelete);

                        int rows = cmd.ExecuteNonQuery();
                        if (rows > 0)
                        {
                            return "Success";
                        }
                        else
                        {
                            return "User not found.";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                return ex.Message;
            }
        }

        public static HashSet<String> AreaFilter(string rank)
        {
            var arealist = new HashSet<String>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    //SQL query for retriving guest on base of ranks
                    var cmd = new SqlCommand("SELECT Area FROM GuestHouses WHERE RankNames=@RankName", conn);
                    cmd.Parameters.AddWithValue("@RankName", rank);

                    //Creating SQLData reader object
                    var reader = cmd.ExecuteReader();

                    //Reading row's one by one
                    while (reader.Read())
                    {
                        // Get  areas from database
                        string areaName = reader["Area"]?.ToString() ?? "";

                        //Check that if the area colume is null or containig the area name or not
                        if (!string.IsNullOrEmpty(areaName))
                        {
                            arealist.Add(areaName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error and return empty list
                System.Diagnostics.Debug.WriteLine($"GetGuestHouses error: {ex.Message}");
                return new HashSet<String>();
            }

            return arealist;
        }

        public static HashSet<String> getAllRankType()
        {
            var rankTypelist = new HashSet<String>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    //SQL query for retriving all rank type
                    var cmd = new SqlCommand("SELECT RankType FROM Ranks", conn);

                    //Creating SQLData reader object
                    var reader = cmd.ExecuteReader();

                    //Reading row's one by one
                    while (reader.Read())
                    {
                        // Get  rank type from database
                        string rankType = reader["RankType"]?.ToString() ?? "";

                        //Check that if the area colume is null or containig the area name or not
                        if (!string.IsNullOrEmpty(rankType))
                        {
                            rankTypelist.Add(rankType);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error and return empty list
                System.Diagnostics.Debug.WriteLine($"GetRanks error: {ex.Message}");
                return new HashSet<String>();
            }

            return rankTypelist;
        }

        public static List<String> getAllAreas()
        {
            var areas = new List<String>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    //SQL query for retriving all rank type
                    var cmd = new SqlCommand("SELECT AreaName FROM Areas", conn);

                    //Creating SQLData reader object
                    var reader = cmd.ExecuteReader();

                    //Reading row's one by one
                    while (reader.Read())
                    {
                        // Get  rank type from database
                        string area = reader["AreaName"]?.ToString() ?? "";

                        //Check that if the area colume is null or containig the area name or not
                        if (!string.IsNullOrEmpty(area))
                        {
                            areas.Add(area);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error and return empty list
                System.Diagnostics.Debug.WriteLine($"GetRanks error: {ex.Message}");
                return new List<String>();
            }

            return areas;
        }

        public static List<String> getAllRanksByType(string rankType)
        {
            var rank = new List<String>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    //SQL query for retriving rank on base of type
                    var cmd = new SqlCommand("SELECT RankName FROM Ranks WHERE RankType=@RankType", conn);
                    cmd.Parameters.AddWithValue("@RankType", rankType);

                    //Creating SQLData reader object
                    var reader = cmd.ExecuteReader();

                    //Reading row's one by one
                    while (reader.Read())
                    {
                        // Get rank name from database
                        string rankName = reader["RankName"]?.ToString() ?? "";

                        //Check that if the area colume is null or containig the area name or not
                        if (!string.IsNullOrEmpty(rankName))
                        {
                            rank.Add(rankName);
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error and return empty list
                System.Diagnostics.Debug.WriteLine($"GetRanks error: {ex.Message}");
                return new List<String>();
            }

            return rank;
        }

        public static List<GuestHouse> getVacantGuestHouse()
        {
            var geuestHouses = new List<GuestHouse>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    //SQL query for retriving rank on base of type
                    var cmd = new SqlCommand("SELECT * FROM GuestHouses WHERE Status = 'Vacant'", conn);

                    //Creating SQLData reader object
                    var reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        geuestHouses.Add(new GuestHouse
                        {
                            Id = (int)reader["Id"],
                            QuarterNo = reader["QuarterNo"].ToString(),
                            Type = reader["Type"].ToString(),
                            Beds = (int)reader["Beds"],
                            Balconies = (int)reader["Balconies"],
                            IsGatedCommunity = (bool)reader["IsGatedCommunity"],
                            Description = reader["Description"].ToString(),
                            Status = reader["Status"].ToString(),
                            Images = reader["ImageUrl"].ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries),
                            ImageUrl = reader["ImageUrl"].ToString(),
                            Rank = reader["Rank"].ToString(),
                            Area = reader["Area"].ToString(),
                            Occupant = reader["Occupant"].ToString(),
                            Unit = reader["Unit"].ToString(),
                            RankType = reader["RankType"].ToString(),
                            // Build amenities array from columns
                            Amenities = new[]
                            {
                            $"{reader["Beds"]} Beds",
                            (reader["IsGatedCommunity"] is bool gated && gated) ? "Gated Community" : "Non-Gated",
                            $"{reader["Balconies"]} Balcony",
                            //reader["SinceYear"] != DBNull.Value ? $"Since {reader["SinceYear"]}" : "Year N/A"
                             }   
                        });
                    }
                }
            }
            catch(Exception ex)
            {
                // Log error and return empty list
                System.Diagnostics.Debug.WriteLine($"GetRanks error: {ex.Message}");
                return new List<GuestHouse>();
            }

            return geuestHouses;
        }

        public static List<GuestHouse> getOccupiedGuestHouse()
        {
            var geuestHouses = new List<GuestHouse>();

            try
            {
                using (var conn = new SqlConnection(_connectionString))
                {
                    conn.Open();
                    //SQL query for retriving rank on base of type
                    var cmd = new SqlCommand("SELECT * FROM GuestHouses WHERE Status = 'Occupied'", conn);

                    //Creating SQLData reader object
                    var reader = cmd.ExecuteReader();

                    while (reader.Read())
                    {
                        geuestHouses.Add(new GuestHouse
                        {
                            Id = (int)reader["Id"],
                            QuarterNo = reader["QuarterNo"].ToString(),
                            Type = reader["Type"].ToString(),
                            Beds = (int)reader["Beds"],
                            Balconies = (int)reader["Balconies"],
                            IsGatedCommunity = (bool)reader["IsGatedCommunity"],
                            Description = reader["Description"].ToString(),
                            Status = reader["Status"].ToString(),
                            Images = reader["ImageUrl"].ToString().Split(new[] { Environment.NewLine }, StringSplitOptions.RemoveEmptyEntries),
                            ImageUrl = reader["ImageUrl"].ToString(),
                            Rank = reader["Rank"].ToString(),
                            Area = reader["Area"].ToString(),
                            Occupant = reader["Occupant"].ToString(),
                            Unit = reader["Unit"].ToString(),
                            RankType = reader["RankType"].ToString(),
                            // Build amenities array from columns
                            Amenities = new[]
                            {
                            $"{reader["Beds"]} Beds",
                            (reader["IsGatedCommunity"] is bool gated && gated) ? "Gated Community" : "Non-Gated",
                            $"{reader["Balconies"]} Balcony",
                            //reader["SinceYear"] != DBNull.Value ? $"Since {reader["SinceYear"]}" : "Year N/A"
                             }
                        });
                    }
                }
            }
            catch (Exception ex)
            {
                // Log error and return empty list
                System.Diagnostics.Debug.WriteLine($"GetRanks error: {ex.Message}");
                return new List<GuestHouse>();
            }

            return geuestHouses;
        }
    }
}