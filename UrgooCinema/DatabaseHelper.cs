using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace UrgooCinema
{
    public static class DatabaseHelper
    {
        // Таны компьютерын SQL Server instance нэрээр солино уу
        // Visual Studio > Tools > Connect to Database дээр дараад сервер нэрийг харна уу
        // Жишээ болгон:
        // - "localhost\\SQLEXPRESS"     (SQL Server Express суулгасан бол)
        // - "(localdb)\\MSSQLLocalDB"   (Visual Studio-тэй нийт LocalDB)
        // - "." эсвэл "localhost"       (Default instance)
        // - "DESKTOP-ABC123\\SQLEXPRESS" (Мшин нэр + instance)
        
        private static readonly string[] PossibleServers = new[]
        {
            "localhost",                  // GARID - SSMS дээр харагддаг сервер
            ".",
            "localhost\\SQLEXPRESS",
            ".\\SQLEXPRESS",
            "(localdb)\\MSSQLLocalDB"
        };

        private static string _connectionString;
        private static List<string> _triedServers = new List<string>();
        public static string ConnectionString 
        { 
            get 
            {
                if (_connectionString == null)
                    _connectionString = DetectConnectionString();
                return _connectionString;
            }
        }

        public static string GetTriedServers()
        {
            return string.Join(", ", _triedServers);
        }

        private static string DetectConnectionString()
        {
            _triedServers.Clear();
            foreach (var server in PossibleServers)
            {
                _triedServers.Add(server);
                string testConnStr = $"Server={server};Database=master;Trusted_Connection=True;TrustServerCertificate=True;Connection Timeout=3;";
                try
                {
                    using (var conn = new SqlConnection(testConnStr))
                    {
                        conn.Open();
                        // Холболт амжилттай бол энд баазыг үүсгэнэ
                        return $"Server={server};Database=UrgooCinemaDB;Trusted_Connection=True;TrustServerCertificate=True;";
                    }
                }
                catch { }
            }
            // Яг байхгүй бол default-аар localhost (GARID) ашиглана
            return "Server=localhost;Database=UrgooCinemaDB;Trusted_Connection=True;TrustServerCertificate=True;";
        }

        public static SqlConnection GetConnection()
        {
            return new SqlConnection(ConnectionString);
        }

        public static SqlConnection GetMasterConnection()
        {
            var builder = new SqlConnectionStringBuilder(ConnectionString)
            {
                InitialCatalog = "master"
            };
            return new SqlConnection(builder.ConnectionString);
        }

        // Бааз, хүснэгт үүсгэх
        public static bool InitializeDatabase()
        {
            // 1. Master бааздаа холбогдож бааз үүсгэнэ
            using (var conn = GetMasterConnection())
            {
                try
                {
                    conn.Open();
                    string createDb = @"
                        IF NOT EXISTS (SELECT * FROM sys.databases WHERE name = 'UrgooCinemaDB')
                        BEGIN
                            CREATE DATABASE UrgooCinemaDB;
                        END";
                    using (var cmd = new SqlCommand(createDb, conn))
                    {
                        cmd.ExecuteNonQuery();
                        System.Diagnostics.Debug.WriteLine("✅ UrgooCinemaDB бааз үүсгэлээ / оллоо");
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Бааз үүсгэхэд алдаа: {ex.Message}\n\nConnection String: {ConnectionString}", 
                        "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }

            // 2. UrgooCinemaDB руу холбогдож хүснэгт үүсгэнэ
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();

                    string createUsers = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Users' AND xtype='U')
                        CREATE TABLE Users (
                            UserId INT IDENTITY(1,1) PRIMARY KEY,
                            Username NVARCHAR(50) NOT NULL UNIQUE,
                            PasswordHash NVARCHAR(255) NOT NULL,
                            Email NVARCHAR(100),
                            FullName NVARCHAR(100),
                            Phone NVARCHAR(20),
                            CreatedAt DATETIME DEFAULT GETDATE()
                        )";
                    
                    string createOrders = @"
                        IF NOT EXISTS (SELECT * FROM sysobjects WHERE name='Orders' AND xtype='U')
                        CREATE TABLE Orders (
                            OrderId INT IDENTITY(1,1) PRIMARY KEY,
                            UserId INT NOT NULL FOREIGN KEY REFERENCES Users(UserId),
                            MovieName NVARCHAR(100) NOT NULL,
                            HallName NVARCHAR(50) NOT NULL,
                            SessionTime NVARCHAR(50) NOT NULL,
                            ShowTime NVARCHAR(50) NOT NULL,
                            Seats NVARCHAR(MAX) NOT NULL,
                            SeatCount INT NOT NULL,
                            TotalAmount DECIMAL(10,2) NOT NULL,
                            OrderDate DATETIME DEFAULT GETDATE()
                        )";

                    // SSMS дээр "хэн юу захиалсан" харах view
                    string createViewZahialga = @"
                        CREATE OR ALTER VIEW vw_Zahialga AS
                        SELECT  o.OrderId AS ZahialgaId, u.FullName AS Zahialagch, u.Username, u.Phone AS Utas,
                                o.MovieName AS Kino, o.HallName AS Salbar, o.SessionTime AS Tanhim, o.ShowTime AS Tsag,
                                REPLACE(REPLACE(REPLACE(o.Seats, '[', ''), ']', ''), '""', '') AS Suudal,
                                o.SeatCount AS TasalbarToo, o.TotalAmount AS NiitDun, o.OrderDate AS ZahialsanOgnoo
                        FROM Orders o
                        JOIN Users u ON u.UserId = o.UserId";

                    // SSMS дээр "хэн хэзээ бүртгүүлсэн" харах view
                    string createViewBurtgel = @"
                        CREATE OR ALTER VIEW vw_Burtgel AS
                        SELECT  u.UserId, u.FullName AS Ner, u.Username, u.Email, u.Phone AS Utas,
                                u.CreatedAt AS BurtguulsenOgnoo,
                                COUNT(o.OrderId) AS ZahialgiinToo,
                                ISNULL(SUM(o.TotalAmount), 0) AS NiitTolsun
                        FROM Users u
                        LEFT JOIN Orders o ON o.UserId = u.UserId
                        GROUP BY u.UserId, u.FullName, u.Username, u.Email, u.Phone, u.CreatedAt";

                    using (var cmd = new SqlCommand(createUsers, conn))
                        cmd.ExecuteNonQuery();
                    using (var cmd = new SqlCommand(createOrders, conn))
                        cmd.ExecuteNonQuery();
                    using (var cmd = new SqlCommand(createViewZahialga, conn))
                        cmd.ExecuteNonQuery();
                    using (var cmd = new SqlCommand(createViewBurtgel, conn))
                        cmd.ExecuteNonQuery();

                    System.Diagnostics.Debug.WriteLine("✅ Users, Orders хүснэгт үүсгэлээ / оллоо");
                    return true;
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Хүснэгт үүсгэхэд алдаа: " + ex.Message, "Алдаа", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return false;
                }
            }
        }

        // SSMS дээр холбогдох серверийн нэр (жишээ нь localhost\SQLEXPRESS)
        public static string ServerName
        {
            get { return new SqlConnectionStringBuilder(ConnectionString).DataSource; }
        }

        // Хэрэглэгч бүртгэх
        public static bool RegisterUser(string username, string password, string email, string fullName, string phone)
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"INSERT INTO Users (Username, PasswordHash, Email, FullName, Phone) 
                                   VALUES (@username, @pass, @email, @fullname, @phone)";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@pass", HashPassword(password));
                        cmd.Parameters.AddWithValue("@email", email ?? "");
                        cmd.Parameters.AddWithValue("@fullname", fullName ?? "");
                        cmd.Parameters.AddWithValue("@phone", phone ?? "");
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
                catch (SqlException ex) when (ex.Number == 2627 || ex.Number == 2601)
                {
                    return false; // Username давхцаж байна
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Бүртгэлтэй алдаа: " + ex.Message);
                    return false;
                }
            }
        }

        // Нэвтрэх
        public static User Login(string username, string password)
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = "SELECT UserId, Username, Email, FullName, Phone FROM Users WHERE Username=@user AND PasswordHash=@pass";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", HashPassword(password));
                        using (var reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                return new User
                                {
                                    UserId = reader.GetInt32(0),
                                    Username = reader.GetString(1),
                                    Email = reader.IsDBNull(2) ? "" : reader.GetString(2),
                                    FullName = reader.IsDBNull(3) ? "" : reader.GetString(3),
                                    Phone = reader.IsDBNull(4) ? "" : reader.GetString(4)
                                };
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Нэвтрэхэд алдаа: " + ex.Message);
                }
            }
            return null;
        }

        // Захиалга хадгалах
        public static bool SaveOrder(int userId, string movieName, string hallName, string sessionTime, string showTime, string seatsJson, int seatCount, decimal totalAmount)
        {
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"INSERT INTO Orders (UserId, MovieName, HallName, SessionTime, ShowTime, Seats, SeatCount, TotalAmount)
                                   VALUES (@uid, @movie, @hall, @session, @showtime, @seats, @count, @total)";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        cmd.Parameters.AddWithValue("@movie", movieName);
                        cmd.Parameters.AddWithValue("@hall", hallName);
                        cmd.Parameters.AddWithValue("@session", sessionTime);
                        cmd.Parameters.AddWithValue("@showtime", showTime);
                        cmd.Parameters.AddWithValue("@seats", seatsJson);
                        cmd.Parameters.AddWithValue("@count", seatCount);
                        cmd.Parameters.AddWithValue("@total", totalAmount);
                        cmd.ExecuteNonQuery();
                        return true;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Захиалга хадгалах алдаа: " + ex.Message);
                    return false;
                }
            }
        }

        // Хэрэглэгчийн захиалгайн түүх
        public static DataTable GetUserOrders(int userId)
        {
            var dt = new DataTable();
            using (var conn = GetConnection())
            {
                try
                {
                    conn.Open();
                    string sql = @"SELECT OrderId, MovieName, HallName, SessionTime, ShowTime, Seats, SeatCount, TotalAmount, OrderDate
                                   FROM Orders WHERE UserId=@uid ORDER BY OrderDate DESC";
                    using (var cmd = new SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", userId);
                        using (var adapter = new SqlDataAdapter(cmd))
                        {
                            adapter.Fill(dt);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Түүх авахад алдаа: " + ex.Message);
                }
            }
            return dt;
        }

        private static string HashPassword(string password)
        {
            using (var sha = System.Security.Cryptography.SHA256.Create())
            {
                var bytes = System.Text.Encoding.UTF8.GetBytes(password + "UrgooSalt2026");
                var hash = sha.ComputeHash(bytes);
                return Convert.ToBase64String(hash);
            }
        }
    }

    public class User
    {
        public int UserId { get; set; }
        public string Username { get; set; }
        public string Email { get; set; }
        public string FullName { get; set; }
        public string Phone { get; set; }
    }

    public static class CurrentUser
    {
        public static User User { get; private set; }
        public static bool IsLoggedIn => User != null;

        public static void SetUser(User user) => User = user;
        public static void Logout() => User = null;
    }
}