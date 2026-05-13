using DeliveryDataAccsessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DeliveryDataAccess
{
    public class RestaurantsDTO
    {
        public int Restaurant_Id { get; set; }
        public int Owner_Id { get; set; }
        public string Restaurant_Name { get; set; }
        public string Phone { get; set; }
        public string Location { get; set; }
        public string Opening_hours { get; set; }
        public bool Is_Open { get; set; }
    }

    public class RestaurantsDataAccess
    {
        public static List<RestaurantsDTO> GetAllRestaurants()
        {
            List<RestaurantsDTO> list = new List<RestaurantsDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Restaurants";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new RestaurantsDTO
                            {
                                Restaurant_Id = Convert.ToInt32(reader["Restaurant_Id"]),
                                Owner_Id = Convert.ToInt32(reader["Owner_Id"]),
                                Restaurant_Name = reader["Restaurant_Name"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Location = reader["Location"].ToString(),
                                Opening_hours = reader["Opening_hours"].ToString(),
                                Is_Open = Convert.ToBoolean(reader["Is_Open"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public static RestaurantsDTO GetRestaurantById(int id)
        {
            RestaurantsDTO r = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Restaurants WHERE Restaurant_Id = @Restaurant_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Restaurant_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            r = new RestaurantsDTO
                            {
                                Restaurant_Id = Convert.ToInt32(reader["Restaurant_Id"]),
                                Owner_Id = Convert.ToInt32(reader["Owner_Id"]),
                                Restaurant_Name = reader["Restaurant_Name"].ToString(),
                                Phone = reader["Phone"].ToString(),
                                Location = reader["Location"].ToString(),
                                Opening_hours = reader["Opening_hours"].ToString(),
                                Is_Open = Convert.ToBoolean(reader["Is_Open"])
                            };
                        }
                    }
                }
            }

            return r;
        }

        public static int AddRestaurant(RestaurantsDTO r)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO Restaurants
                (Owner_Id, Restaurant_Name, Phone, Location, Opening_hours, Is_Open)
                VALUES
                (@Owner_Id, @Restaurant_Name, @Phone, @Location, @Opening_hours, @Is_Open);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Owner_Id", r.Owner_Id);
                    cmd.Parameters.AddWithValue("@Restaurant_Name", r.Restaurant_Name);
                    cmd.Parameters.AddWithValue("@Phone", r.Phone);
                    cmd.Parameters.AddWithValue("@Location", r.Location);
                    cmd.Parameters.AddWithValue("@Opening_hours", r.Opening_hours);
                    cmd.Parameters.AddWithValue("@Is_Open", r.Is_Open);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdateRestaurant(RestaurantsDTO r)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE Restaurants SET
                    Owner_Id = @Owner_Id,
                    Restaurant_Name = @Restaurant_Name,
                    Phone = @Phone,
                    Location = @Location,
                    Opening_hours = @Opening_hours,
                    Is_Open = @Is_Open
                WHERE Restaurant_Id = @Restaurant_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Restaurant_Id", r.Restaurant_Id);
                    cmd.Parameters.AddWithValue("@Owner_Id", r.Owner_Id);
                    cmd.Parameters.AddWithValue("@Restaurant_Name", r.Restaurant_Name);
                    cmd.Parameters.AddWithValue("@Phone", r.Phone);
                    cmd.Parameters.AddWithValue("@Location", r.Location);
                    cmd.Parameters.AddWithValue("@Opening_hours", r.Opening_hours);
                    cmd.Parameters.AddWithValue("@Is_Open", r.Is_Open);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeleteRestaurant(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM Restaurants WHERE Restaurant_Id = @Restaurant_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Restaurant_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}