using DeliveryDataAccsessLayer;
using Microsoft.Data.SqlClient;
using System;
using System.Collections.Generic;

namespace DeliveryDataAccess
{
    public class ReviewsDTO
    {
        public int Review_Id { get; set; }
        public int User_Id { get; set; }
        public int Restaurant_Id { get; set; }
        public int Rating { get; set; } // 1 - 5
        public string Comment { get; set; }
        public DateTime Review_Date { get; set; }
    }

    public class ReviewsDataAccess
    {
        public static List<ReviewsDTO> GetAllReviews()
        {
            List<ReviewsDTO> list = new List<ReviewsDTO>();

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Reviews";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            list.Add(new ReviewsDTO
                            {
                                Review_Id = Convert.ToInt32(reader["Review_Id"]),
                                User_Id = Convert.ToInt32(reader["User_Id"]),
                                Restaurant_Id = Convert.ToInt32(reader["Restaurant_Id"]),
                                Rating = Convert.ToInt32(reader["Rating"]),
                                Comment = reader["Comment"].ToString(),
                                Review_Date = Convert.ToDateTime(reader["Review_Date"])
                            });
                        }
                    }
                }
            }

            return list;
        }

        public static ReviewsDTO GetReviewById(int id)
        {
            ReviewsDTO r = null;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "SELECT * FROM Reviews WHERE Review_Id = @Review_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Review_Id", id);

                    conn.Open();

                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            r = new ReviewsDTO
                            {
                                Review_Id = Convert.ToInt32(reader["Review_Id"]),
                                User_Id = Convert.ToInt32(reader["User_Id"]),
                                Restaurant_Id = Convert.ToInt32(reader["Restaurant_Id"]),
                                Rating = Convert.ToInt32(reader["Rating"]),
                                Comment = reader["Comment"].ToString(),
                                Review_Date = Convert.ToDateTime(reader["Review_Date"])
                            };
                        }
                    }
                }
            }

            return r;
        }

        public static int AddReview(ReviewsDTO r)
        {
            int id = -1;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                INSERT INTO Reviews
                (User_Id, Restaurant_Id, Rating, Comment, Review_Date)
                VALUES
                (@User_Id, @Restaurant_Id, @Rating, @Comment, @Review_Date);
                SELECT SCOPE_IDENTITY();";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@User_Id", r.User_Id);
                    cmd.Parameters.AddWithValue("@Restaurant_Id", r.Restaurant_Id);
                    cmd.Parameters.AddWithValue("@Rating", r.Rating);
                    cmd.Parameters.AddWithValue("@Comment", r.Comment);
                    cmd.Parameters.AddWithValue("@Review_Date", r.Review_Date);

                    conn.Open();

                    object result = cmd.ExecuteScalar();

                    if (result != null)
                        id = Convert.ToInt32(result);
                }
            }

            return id;
        }

        public static bool UpdateReview(ReviewsDTO r)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = @"
                UPDATE Reviews SET
                    User_Id = @User_Id,
                    Restaurant_Id = @Restaurant_Id,
                    Rating = @Rating,
                    Comment = @Comment,
                    Review_Date = @Review_Date
                WHERE Review_Id = @Review_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Review_Id", r.Review_Id);
                    cmd.Parameters.AddWithValue("@User_Id", r.User_Id);
                    cmd.Parameters.AddWithValue("@Restaurant_Id", r.Restaurant_Id);
                    cmd.Parameters.AddWithValue("@Rating", r.Rating);
                    cmd.Parameters.AddWithValue("@Comment", r.Comment);
                    cmd.Parameters.AddWithValue("@Review_Date", r.Review_Date);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }

        public static bool DeleteReview(int id)
        {
            int rows = 0;

            using (SqlConnection conn =
                new SqlConnection(clsDataAccessSettings.ConnectionString))
            {
                string query = "DELETE FROM Reviews WHERE Review_Id = @Review_Id";

                using (SqlCommand cmd = new SqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@Review_Id", id);

                    conn.Open();
                    rows = cmd.ExecuteNonQuery();
                }
            }

            return rows > 0;
        }
    }
}