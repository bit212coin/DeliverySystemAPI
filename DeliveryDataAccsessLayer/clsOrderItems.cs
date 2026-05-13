using DeliveryDataAccsessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DeliveryDataAccess
{
    public class OrderItemsDTO
    {
        public int Order_Item_Id { get; set; }
        public int Order_Id { get; set; }
        public int Item_Id { get; set; }
        public string Item_Name_Snapshot { get; set; } // مهم حتى لو تغير اسم المنيو
        public int Quantity { get; set; }
        public decimal Price { get; set; } // سعر وقت الطلب
    }

    public class OrderItemsDataAccess
    {
        public static List<OrderItemsDTO> GetAllOrderItems()
        {
            List<OrderItemsDTO> list = new List<OrderItemsDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM OrderItems";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new OrderItemsDTO
                            {
                                Order_Item_Id = Convert.ToInt32(reader["Order_Item_Id"]),
                                Order_Id = Convert.ToInt32(reader["Order_Id"]),
                                Item_Id = Convert.ToInt32(reader["Item_Id"]),
                                Item_Name_Snapshot = reader["Item_Name_Snapshot"].ToString(),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                Price = Convert.ToDecimal(reader["Price"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public static OrderItemsDTO GetOrderItemById(int id)
        {
            OrderItemsDTO item = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM OrderItems WHERE Order_Item_Id = @Order_Item_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Order_Item_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            item = new OrderItemsDTO
                            {
                                Order_Item_Id = Convert.ToInt32(reader["Order_Item_Id"]),
                                Order_Id = Convert.ToInt32(reader["Order_Id"]),
                                Item_Id = Convert.ToInt32(reader["Item_Id"]),
                                Item_Name_Snapshot = reader["Item_Name_Snapshot"].ToString(),
                                Quantity = Convert.ToInt32(reader["Quantity"]),
                                Price = Convert.ToDecimal(reader["Price"])
                            };
                        }
                    }
                }
            }

            return item;
        }

        public static int AddOrderItem(OrderItemsDTO item)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO OrderItems
                (Order_Id, Item_Id, Item_Name_Snapshot, Quantity, Price)
                VALUES
                (@Order_Id, @Item_Id, @Item_Name_Snapshot, @Quantity, @Price);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Order_Id", item.Order_Id);
                    cmd.Parameters.AddWithValue("@Item_Id", item.Item_Id);
                    cmd.Parameters.AddWithValue("@Item_Name_Snapshot", item.Item_Name_Snapshot);
                    cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    cmd.Parameters.AddWithValue("@Price", item.Price);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdateOrderItem(OrderItemsDTO item)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE OrderItems SET
                    Order_Id = @Order_Id,
                    Item_Id = @Item_Id,
                    Item_Name_Snapshot = @Item_Name_Snapshot,
                    Quantity = @Quantity,
                    Price = @Price
                WHERE Order_Item_Id = @Order_Item_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Order_Item_Id", item.Order_Item_Id);
                    cmd.Parameters.AddWithValue("@Order_Id", item.Order_Id);
                    cmd.Parameters.AddWithValue("@Item_Id", item.Item_Id);
                    cmd.Parameters.AddWithValue("@Item_Name_Snapshot", item.Item_Name_Snapshot);
                    cmd.Parameters.AddWithValue("@Quantity", item.Quantity);
                    cmd.Parameters.AddWithValue("@Price", item.Price);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeleteOrderItem(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM OrderItems WHERE Order_Item_Id = @Order_Item_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Order_Item_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}