using DeliveryDataAccsessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DeliveryDataAccess
{
    public class MenuItemsDTO
    {
        public int Item_Id { get; set; }
        public int Restaurant_Id { get; set; }
        public int Category_Id { get; set; }
        public string Item_Name { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }
        public bool Is_Available { get; set; }
        public DateTime Created_At { get; set; }
    }

    public class MenuItemsDataAccess
    {
        public static List<MenuItemsDTO> GetAllMenuItems()
        {
            List<MenuItemsDTO> list = new List<MenuItemsDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM MenuItems";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new MenuItemsDTO
                            {
                                Item_Id = Convert.ToInt32(reader["Item_Id"]),
                                Restaurant_Id = Convert.ToInt32(reader["Restaurant_Id"]),
                                Category_Id = Convert.ToInt32(reader["Category_Id"]),
                                Item_Name = reader["Item_Name"].ToString(),
                                Description = reader["Description"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                Is_Available = Convert.ToBoolean(reader["Is_Available"]),
                                Created_At = Convert.ToDateTime(reader["Created_At"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public static MenuItemsDTO GetMenuItemById(int id)
        {
            MenuItemsDTO item = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM MenuItems WHERE Item_Id = @Item_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Item_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new MenuItemsDTO
                            {
                                Item_Id = Convert.ToInt32(reader["Item_Id"]),
                                Restaurant_Id = Convert.ToInt32(reader["Restaurant_Id"]),
                                Category_Id = Convert.ToInt32(reader["Category_Id"]),
                                Item_Name = reader["Item_Name"].ToString(),
                                Description = reader["Description"].ToString(),
                                Price = Convert.ToDecimal(reader["Price"]),
                                Is_Available = Convert.ToBoolean(reader["Is_Available"]),
                                Created_At = Convert.ToDateTime(reader["Created_At"])
                            };
                        }
                    }
                }
            }

            return item;
        }

        public static int AddMenuItem(MenuItemsDTO item)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO MenuItems
                (Restaurant_Id, Category_Id, Item_Name, Description, Price, Is_Available, Created_At)
                VALUES
                (@Restaurant_Id, @Category_Id, @Item_Name, @Description, @Price, @Is_Available, @Created_At);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Restaurant_Id", item.Restaurant_Id);
                    cmd.Parameters.AddWithValue("@Category_Id", item.Category_Id);
                    cmd.Parameters.AddWithValue("@Item_Name", item.Item_Name);
                    cmd.Parameters.AddWithValue("@Description", item.Description);
                    cmd.Parameters.AddWithValue("@Price", item.Price);
                    cmd.Parameters.AddWithValue("@Is_Available", item.Is_Available);
                    cmd.Parameters.AddWithValue("@Created_At", item.Created_At);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdateMenuItem(MenuItemsDTO item)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE MenuItems SET
                    Restaurant_Id = @Restaurant_Id,
                    Category_Id = @Category_Id,
                    Item_Name = @Item_Name,
                    Description = @Description,
                    Price = @Price,
                    Is_Available = @Is_Available
                WHERE Item_Id = @Item_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Item_Id", item.Item_Id);
                    cmd.Parameters.AddWithValue("@Restaurant_Id", item.Restaurant_Id);
                    cmd.Parameters.AddWithValue("@Category_Id", item.Category_Id);
                    cmd.Parameters.AddWithValue("@Item_Name", item.Item_Name);
                    cmd.Parameters.AddWithValue("@Description", item.Description);
                    cmd.Parameters.AddWithValue("@Price", item.Price);
                    cmd.Parameters.AddWithValue("@Is_Available", item.Is_Available);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeleteMenuItem(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM MenuItems WHERE Item_Id = @Item_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Item_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}