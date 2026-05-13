using DeliveryDataAccsessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DeliveryDataAccess
{
    public class DriversDTO
    {
        public int Driver_Id { get; set; }
        public int User_Id { get; set; }
        public string License_Number { get; set; }
        public string Driver_Status { get; set; } // Available / Busy / Offline
        public string Current_Location { get; set; }
    }

    public class DriversDataAccess
    {
        public static List<DriversDTO> GetAllDrivers()
        {
            List<DriversDTO> list = new List<DriversDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Drivers";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new DriversDTO
                            {
                                Driver_Id = Convert.ToInt32(reader["Driver_Id"]),
                                User_Id = Convert.ToInt32(reader["User_Id"]),
                                License_Number = reader["License_Number"].ToString(),
                                Driver_Status = reader["Driver_Status"].ToString(),
                                Current_Location = reader["Current_Location"].ToString()
                            });
                        }
                    }
                }
            }

            return list;
        }

        public static DriversDTO GetDriverById(int id)
        {
            DriversDTO d = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Drivers WHERE Driver_Id = @Driver_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Driver_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            d = new DriversDTO
                            {
                                Driver_Id = Convert.ToInt32(reader["Driver_Id"]),
                                User_Id = Convert.ToInt32(reader["User_Id"]),
                                License_Number = reader["License_Number"].ToString(),
                                Driver_Status = reader["Driver_Status"].ToString(),
                                Current_Location = reader["Current_Location"].ToString()
                            };
                        }
                    }
                }
            }

            return d;
        }

        public static int AddDriver(DriversDTO d)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO Drivers
                (User_Id, License_Number, Driver_Status, Current_Location)
                VALUES
                (@User_Id, @License_Number, @Driver_Status, @Current_Location);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@User_Id", d.User_Id);
                    cmd.Parameters.AddWithValue("@License_Number", d.License_Number);
                    cmd.Parameters.AddWithValue("@Driver_Status", d.Driver_Status);
                    cmd.Parameters.AddWithValue("@Current_Location", d.Current_Location);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdateDriver(DriversDTO d)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE Drivers SET
                    User_Id = @User_Id,
                    License_Number = @License_Number,
                    Driver_Status = @Driver_Status,
                    Current_Location = @Current_Location
                WHERE Driver_Id = @Driver_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Driver_Id", d.Driver_Id);
                    cmd.Parameters.AddWithValue("@User_Id", d.User_Id);
                    cmd.Parameters.AddWithValue("@License_Number", d.License_Number);
                    cmd.Parameters.AddWithValue("@Driver_Status", d.Driver_Status);
                    cmd.Parameters.AddWithValue("@Current_Location", d.Current_Location);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeleteDriver(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM Drivers WHERE Driver_Id = @Driver_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Driver_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}