using DeliveryDataAccsessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DeliveryDataAccess
{
    public class OrdersDTO
    {
        public int Order_Id { get; set; }
        public int User_Id { get; set; }
        public int? Driver_Id { get; set; }      // ممكن يكون null بالبداية
        public int Restaurant_Id { get; set; }
        public string Order_Status { get; set; }  // Pending / OnTheWay / Delivered / Cancelled
        public decimal Total_Price { get; set; }
        public string Delivery_Address { get; set; }
        public DateTime Order_Date { get; set; }
    }

    public class OrdersDataAccess
    {
        public static List<OrdersDTO> GetAllOrders()
        {
            List<OrdersDTO> list = new List<OrdersDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Orders";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new OrdersDTO
                            {
                                Order_Id = Convert.ToInt32(reader["Order_Id"]),
                                User_Id = Convert.ToInt32(reader["User_Id"]),
                                Driver_Id = reader["Driver_Id"] == DBNull.Value ? null : Convert.ToInt32(reader["Driver_Id"]),
                                Restaurant_Id = Convert.ToInt32(reader["Restaurant_Id"]),
                                Order_Status = reader["Order_Status"].ToString(),
                                Total_Price = Convert.ToDecimal(reader["Total_Price"]),
                                Delivery_Address = reader["Delivery_Address"].ToString(),
                                Order_Date = Convert.ToDateTime(reader["Order_Date"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public static OrdersDTO GetOrderById(int id)
        {
            OrdersDTO order = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Orders WHERE Order_Id = @Order_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Order_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            order = new OrdersDTO
                            {
                                Order_Id = Convert.ToInt32(reader["Order_Id"]),
                                User_Id = Convert.ToInt32(reader["User_Id"]),
                                Driver_Id = reader["Driver_Id"] == DBNull.Value ? null : Convert.ToInt32(reader["Driver_Id"]),
                                Restaurant_Id = Convert.ToInt32(reader["Restaurant_Id"]),
                                Order_Status = reader["Order_Status"].ToString(),
                                Total_Price = Convert.ToDecimal(reader["Total_Price"]),
                                Delivery_Address = reader["Delivery_Address"].ToString(),
                                Order_Date = Convert.ToDateTime(reader["Order_Date"])
                            };
                        }
                    }
                }
            }

            return order;
        }

        public static int AddOrder(OrdersDTO o)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO Orders
                (User_Id, Driver_Id, Restaurant_Id, Order_Status, Total_Price, Delivery_Address, Order_Date)
                VALUES
                (@User_Id, @Driver_Id, @Restaurant_Id, @Order_Status, @Total_Price, @Delivery_Address, @Order_Date);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@User_Id", o.User_Id);

                    if (o.Driver_Id.HasValue)
                        cmd.Parameters.AddWithValue("@Driver_Id", o.Driver_Id);
                    else
                        cmd.Parameters.AddWithValue("@Driver_Id", DBNull.Value);

                    cmd.Parameters.AddWithValue("@Restaurant_Id", o.Restaurant_Id);
                    cmd.Parameters.AddWithValue("@Order_Status", o.Order_Status);
                    cmd.Parameters.AddWithValue("@Total_Price", o.Total_Price);
                    cmd.Parameters.AddWithValue("@Delivery_Address", o.Delivery_Address);
                    cmd.Parameters.AddWithValue("@Order_Date", o.Order_Date);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdateOrder(OrdersDTO o)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE Orders SET
                    User_Id = @User_Id,
                    Driver_Id = @Driver_Id,
                    Restaurant_Id = @Restaurant_Id,
                    Order_Status = @Order_Status,
                    Total_Price = @Total_Price,
                    Delivery_Address = @Delivery_Address
                WHERE Order_Id = @Order_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Order_Id", o.Order_Id);
                    cmd.Parameters.AddWithValue("@User_Id", o.User_Id);

                    if (o.Driver_Id.HasValue)
                        cmd.Parameters.AddWithValue("@Driver_Id", o.Driver_Id);
                    else
                        cmd.Parameters.AddWithValue("@Driver_Id", DBNull.Value);

                    cmd.Parameters.AddWithValue("@Restaurant_Id", o.Restaurant_Id);
                    cmd.Parameters.AddWithValue("@Order_Status", o.Order_Status);
                    cmd.Parameters.AddWithValue("@Total_Price", o.Total_Price);
                    cmd.Parameters.AddWithValue("@Delivery_Address", o.Delivery_Address);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeleteOrder(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM Orders WHERE Order_Id = @Order_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Order_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}