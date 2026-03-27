using System;
using System.Collections.Generic;
using MySql.Data.MySqlClient;

namespace inventory_manager
{
    public static class DataManager
    {
        // Added SslMode=none to prevent connection timeouts/handshake errors
        private static readonly string connectionString =
            "server=localhost;user=root;password=;database=inventory_db;AllowPublicKeyRetrieval=True;SslMode=none;";        // ---------- USER METHODS ----------

        // This is the method your TaskForm needs to fill the "Assign To" dropdown
        public static List<User> GetAllUsers()
        {
            var users = new List<User>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT UserID, Username, FullName, Role FROM users ORDER BY FullName ASC";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        users.Add(new User
                        {
                            UserID = reader.GetInt32("UserID"),
                            Username = reader.GetString("Username"),
                            FullName = reader.GetString("FullName"),
                            Role = reader.GetString("Role")
                        });
                    }
                }
            }
            return users;
        }

        public static User ValidateLogin(string username, string password)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT UserID, Username, FullName, Role FROM users WHERE Username = @user AND Password = @pass";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@user", username);
                    cmd.Parameters.AddWithValue("@pass", password);
                    using (var reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            return new User
                            {
                                UserID = reader.GetInt32("UserID"),
                                Username = reader.GetString("Username"),
                                FullName = reader.GetString("FullName"),
                                Role = reader.GetString("Role")
                            };
                        }
                    }
                }
            }
            return null;
        }

        public static bool RegisterUser(string username, string password, string fullName, string role = "Staff")
        {
            try
            {
                using (var conn = new MySqlConnection(connectionString))
                {
                    conn.Open();
                    string query = "INSERT INTO users (Username, Password, FullName, Role) VALUES (@user, @pass, @name, @role)";
                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@user", username);
                        cmd.Parameters.AddWithValue("@pass", password);
                        cmd.Parameters.AddWithValue("@name", fullName);
                        cmd.Parameters.AddWithValue("@role", role);
                        cmd.ExecuteNonQuery();
                    }
                }
                return true;
            }
            catch (MySqlException) { return false; }
        }

        // ---------- PRODUCT METHODS ----------
        public static List<Product> GetAllProducts()
        {
            var products = new List<Product>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM products ORDER BY Name";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        products.Add(new Product
                        {
                            ProductID = reader.GetInt32("ProductID"),
                            Name = reader.GetString("Name"),
                            Category = reader.IsDBNull(reader.GetOrdinal("Category")) ? "" : reader.GetString("Category"),
                            UnitPrice = reader.GetDecimal("UnitPrice"),
                            CurrentStock = reader.GetInt32("CurrentStock"),
                            ReorderLevel = reader.GetInt32("ReorderLevel"),
                            Supplier = reader.IsDBNull(reader.GetOrdinal("Supplier")) ? "" : reader.GetString("Supplier")
                        });
                    }
                }
            }
            return products;
        }

        // ---------- TASK METHODS ----------

        public static void CreateTask(string title, int assignedId, DateTime dueDate)
        {
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "INSERT INTO tasks (Title, Status, AssignedToId, DueDate) VALUES (@title, 'Pending', @staffId, @due)";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@title", title);
                    cmd.Parameters.AddWithValue("@staffId", assignedId);
                    cmd.Parameters.AddWithValue("@due", dueDate);
                    cmd.ExecuteNonQuery();
                }
            }
        }

        public static List<TaskItem> GetAllTasks()
        {
            var tasks = new List<TaskItem>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT t.*, u.FullName as StaffName FROM tasks t LEFT JOIN users u ON t.AssignedToId = u.UserID ORDER BY t.DueDate ASC";
                using (var cmd = new MySqlCommand(query, conn))
                using (var reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        tasks.Add(new TaskItem
                        {
                            Title = reader.GetString("Title"),
                            Status = reader.GetString("Status"),
                            AssignedToName = reader.IsDBNull(reader.GetOrdinal("StaffName")) ? "Unassigned" : reader.GetString("StaffName"),
                            DueDate = reader.IsDBNull(reader.GetOrdinal("DueDate")) ? (DateTime?)null : reader.GetDateTime("DueDate")
                        });
                    }
                }
            }
            return tasks;
        }

        public static List<TaskItem> GetTasksForUser(int userId)
        {
            var tasks = new List<TaskItem>();
            using (var conn = new MySqlConnection(connectionString))
            {
                conn.Open();
                string query = "SELECT * FROM tasks WHERE AssignedToId = @id ORDER BY DueDate ASC";
                using (var cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@id", userId);
                    using (var reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            tasks.Add(new TaskItem
                            {
                                Title = reader.GetString("Title"),
                                Status = reader.GetString("Status"),
                                DueDate = reader.IsDBNull(reader.GetOrdinal("DueDate")) ? (DateTime?)null : reader.GetDateTime("DueDate")
                            });
                        }
                    }
                }
            }
            return tasks;
        }
    }
}