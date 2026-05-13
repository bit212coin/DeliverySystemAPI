using DeliveryDataAccsessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DeliveryDataAccess
{
    public class UsersDTO
    {
        public int User_Id { get; set; }
        public string Full_Name { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public string Password { get; set; }
        public int Role_Id { get; set; }
        public DateTime Created_At { get; set; }
        public bool Is_Active { get; set; }
    }

    public class UsersDataAccess
    {
        public static List<UsersDTO> GetAllUsers()
        {
            List<UsersDTO> users = new List<UsersDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Users";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            users.Add(new UsersDTO
                            {
                                User_Id = Convert.ToInt32(reader["User_Id"]),
                                Full_Name = reader["Full_Name"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString(),
                                Address = reader["Address"].ToString(),
                                Password = reader["Password_Hash"].ToString(),
                                Role_Id = Convert.ToInt32(reader["Role_Id"]),
                                Created_At = Convert.ToDateTime(reader["Created_At"]),
                                Is_Active = Convert.ToBoolean(reader["Is_Active"])
                            });
                        }
                    }
                }
            }

            return users;
        }

        public static UsersDTO GetUserById(int id)
        {
            UsersDTO user = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Users WHERE User_Id = @User_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@User_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            user = new UsersDTO
                            {
                                User_Id = Convert.ToInt32(reader["User_Id"]),
                                Full_Name = reader["Full_Name"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Email = reader["Email"].ToString(),
                                Address = reader["Address"].ToString(),
                                Password = reader["Password_Hash"].ToString(),
                                Role_Id = Convert.ToInt32(reader["Role_Id"]),
                                Created_At = Convert.ToDateTime(reader["Created_At"]),
                                Is_Active = Convert.ToBoolean(reader["Is_Active"])
                            };
                        }
                    }
                }
            }

            return user;
        }

        public static int AddUser(UsersDTO user)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO Users
                (Full_Name, Phone, Email, Address, Password_Hash, Role_Id, Created_At, Is_Active)
                VALUES
                (@Full_Name, @Phone, @Email, @Address, @Password, @Role_Id, @Created_At, @Is_Active);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Full_Name", user.Full_Name);
                    cmd.Parameters.AddWithValue("@Phone", user.Phone);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Address", user.Address);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    cmd.Parameters.AddWithValue("@Role_Id", user.Role_Id);
                    cmd.Parameters.AddWithValue("@Created_At", user.Created_At);
                    cmd.Parameters.AddWithValue("@Is_Active", user.Is_Active);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdateUser(UsersDTO user)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE Users SET
                    Full_Name = @Full_Name,
                    Phone = @Phone,
                    Email = @Email,
                    Address = @Address,
                    Password_Hash = @Password,
                    Role_Id = @Role_Id,
                    Is_Active = @Is_Active
                WHERE User_Id = @User_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@User_Id", user.User_Id);
                    cmd.Parameters.AddWithValue("@Full_Name", user.Full_Name);
                    cmd.Parameters.AddWithValue("@Phone", user.Phone);
                    cmd.Parameters.AddWithValue("@Email", user.Email);
                    cmd.Parameters.AddWithValue("@Address", user.Address);
                    cmd.Parameters.AddWithValue("@Password", user.Password);
                    cmd.Parameters.AddWithValue("@Role_Id", user.Role_Id);
                    cmd.Parameters.AddWithValue("@Is_Active", user.Is_Active);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeleteUser(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM Users WHERE User_Id = @User_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@User_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}