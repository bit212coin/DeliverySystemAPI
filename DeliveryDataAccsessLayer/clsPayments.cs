using DeliveryDataAccsessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DeliveryDataAccess
{
    public class PaymentsDTO
    {
        public int Payment_Id { get; set; }
        public int Order_Id { get; set; }
        public string Payment_Method { get; set; }   // Cash / Card / Online
        public string Payment_Status { get; set; }   // Pending / Paid / Failed
        public string Transaction_Id { get; set; }   // ممكن يكون null بالكاش
        public DateTime Payment_Date { get; set; }
    }

    public class PaymentsDataAccess
    {
        public static List<PaymentsDTO> GetAllPayments()
        {
            List<PaymentsDTO> list = new List<PaymentsDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Payments";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new PaymentsDTO
                            {
                                Payment_Id = Convert.ToInt32(reader["Payment_Id"]),
                                Order_Id = Convert.ToInt32(reader["Order_Id"]),
                                Payment_Method = reader["Payment_Method"].ToString(),
                                Payment_Status = reader["Payment_Status"].ToString(),
                                Transaction_Id = reader["Transaction_Id"] == DBNull.Value
                                    ? null
                                    : reader["Transaction_Id"].ToString(),
                                Payment_Date = Convert.ToDateTime(reader["Payment_Date"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public static PaymentsDTO GetPaymentById(int id)
        {
            PaymentsDTO p = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Payments WHERE Payment_Id = @Payment_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Payment_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            p = new PaymentsDTO
                            {
                                Payment_Id = Convert.ToInt32(reader["Payment_Id"]),
                                Order_Id = Convert.ToInt32(reader["Order_Id"]),
                                Payment_Method = reader["Payment_Method"].ToString(),
                                Payment_Status = reader["Payment_Status"].ToString(),
                                Transaction_Id = reader["Transaction_Id"] == DBNull.Value
                                    ? null
                                    : reader["Transaction_Id"].ToString(),
                                Payment_Date = Convert.ToDateTime(reader["Payment_Date"])
                            };
                        }
                    }
                }
            }

            return p;
        }

        public static int AddPayment(PaymentsDTO p)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO Payments
                (Order_Id, Payment_Method, Payment_Status, Transaction_Id, Payment_Date)
                VALUES
                (@Order_Id, @Payment_Method, @Payment_Status, @Transaction_Id, @Payment_Date);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Order_Id", p.Order_Id);
                    cmd.Parameters.AddWithValue("@Payment_Method", p.Payment_Method);
                    cmd.Parameters.AddWithValue("@Payment_Status", p.Payment_Status);

                    if (p.Transaction_Id != null)
                        cmd.Parameters.AddWithValue("@Transaction_Id", p.Transaction_Id);
                    else
                        cmd.Parameters.AddWithValue("@Transaction_Id", DBNull.Value);

                    cmd.Parameters.AddWithValue("@Payment_Date", p.Payment_Date);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdatePayment(PaymentsDTO p)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE Payments SET
                    Order_Id = @Order_Id,
                    Payment_Method = @Payment_Method,
                    Payment_Status = @Payment_Status,
                    Transaction_Id = @Transaction_Id,
                    Payment_Date = @Payment_Date
                WHERE Payment_Id = @Payment_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Payment_Id", p.Payment_Id);
                    cmd.Parameters.AddWithValue("@Order_Id", p.Order_Id);
                    cmd.Parameters.AddWithValue("@Payment_Method", p.Payment_Method);
                    cmd.Parameters.AddWithValue("@Payment_Status", p.Payment_Status);

                    if (p.Transaction_Id != null)
                        cmd.Parameters.AddWithValue("@Transaction_Id", p.Transaction_Id);
                    else
                        cmd.Parameters.AddWithValue("@Transaction_Id", DBNull.Value);

                    cmd.Parameters.AddWithValue("@Payment_Date", p.Payment_Date);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeletePayment(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM Payments WHERE Payment_Id = @Payment_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Payment_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}