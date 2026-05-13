using DeliveryDataAccsessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DeliveryDataAccess
{
    public class CategoriesDTO
    {
        public int Category_Id { get; set; }
        public string Category_Name { get; set; }
    }

    public class CategoriesDataAccess
    {
        public static List<CategoriesDTO> GetAllCategories()
        {
            List<CategoriesDTO> list = new List<CategoriesDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Categories";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new CategoriesDTO
                            {
                                Category_Id = Convert.ToInt32(reader["Category_Id"]),
                                Category_Name = reader["Category_Name"].ToString()
                            });
                        }
                    }
                }
            }

            return list;
        }

        public static CategoriesDTO GetCategoryById(int id)
        {
            CategoriesDTO c = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Categories WHERE Category_Id = @Category_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Category_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            c = new CategoriesDTO
                            {
                                Category_Id = Convert.ToInt32(reader["Category_Id"]),
                                Category_Name = reader["Category_Name"].ToString()
                            };
                        }
                    }
                }
            }

            return c;
        }

        public static int AddCategory(CategoriesDTO c)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO Categories (Category_Name)
                VALUES (@Category_Name);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Category_Name", c.Category_Name);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdateCategory(CategoriesDTO c)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE Categories SET
                    Category_Name = @Category_Name
                WHERE Category_Id = @Category_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Category_Id", c.Category_Id);
                    cmd.Parameters.AddWithValue("@Category_Name", c.Category_Name);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeleteCategory(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM Categories WHERE Category_Id = @Category_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Category_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}