using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsReviewsBus
    {
        public static List<ReviewsDTO> GetAllReviews()
        {
            return ReviewsDataAccess.GetAllReviews();
        }

        public static ReviewsDTO GetReviewById(int id)
        {
            if (id <= 0)
                return null;

            return ReviewsDataAccess.GetReviewById(id);
        }

        public static int AddReview(ReviewsDTO r)
        {
            if (r == null)
                return -1;

            // Business Rules
            if (r.User_Id <= 0 || r.Restaurant_Id <= 0)
                return -1;

            if (r.Rating < 1 || r.Rating > 5)
                return -1;

            if (string.IsNullOrEmpty(r.Comment))
                r.Comment = ""; // أو ترفض حسب نظامك

            r.Review_Date = DateTime.Now;

            return ReviewsDataAccess.AddReview(r);
        }

        public static bool UpdateReview(ReviewsDTO r)
        {
            if (r == null || r.Review_Id <= 0)
                return false;

            if (r.Rating < 1 || r.Rating > 5)
                return false;

            return ReviewsDataAccess.UpdateReview(r);
        }

        public static bool DeleteReview(int id)
        {
            if (id <= 0)
                return false;

            return ReviewsDataAccess.DeleteReview(id);
        }

        public static double GetRestaurantRating(int restaurantId)
        {
            var reviews = ReviewsDataAccess.GetAllReviews();

            int count = 0;
            int sum = 0;

            foreach (var r in reviews)
            {
                if (r.Restaurant_Id == restaurantId)
                {
                    sum += r.Rating;
                    count++;
                }
            }

            if (count == 0)
                return 0;

            return (double)sum / count;
        }
    }
}
