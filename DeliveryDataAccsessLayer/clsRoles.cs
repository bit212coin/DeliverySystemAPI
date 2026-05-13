using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;
using Microsoft.Data.SqlClient;

namespace DeliveryDataAccess
{
    public class RolesDTO
    {
        public int Role_Id { get; set; }
        public string Role_Name { get; set; }
    }

    public class RolesDataAccess
    {
        public static List<RolesDTO> GetAllRoles()
        {
            List<RolesDTO> roles = new List<RolesDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Roles";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            roles.Add(new RolesDTO
                            {
                                Role_Id = Convert.ToInt32(reader["Role_Id"]),
                                Role_Name = reader["Role_Name"].ToString()
                            });
                        }
                    }
                }
            }

            return roles;
        }

        public static RolesDTO GetRoleById(int id)
        {
            RolesDTO role = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Roles WHERE Role_Id = @Role_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Role_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            role = new RolesDTO
                            {
                                Role_Id = Convert.ToInt32(reader["Role_Id"]),
                                Role_Name = reader["Role_Name"].ToString()
                            };
                        }
                    }
                }
            }

            return role;
        }

        public static int AddRole(RolesDTO role)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO Roles (Role_Name)
                VALUES (@Role_Name);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Role_Name", role.Role_Name);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdateRole(RolesDTO role)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE Roles SET
                    Role_Name = @Role_Name
                WHERE Role_Id = @Role_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Role_Id", role.Role_Id);
                    cmd.Parameters.AddWithValue("@Role_Name", role.Role_Name);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeleteRole(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM Roles WHERE Role_Id = @Role_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Role_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}