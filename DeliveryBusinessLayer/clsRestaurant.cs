using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsRestaurantsBus
    {
        public static List<RestaurantsDTO> GetAllRestaurants()
        {
            return RestaurantsDataAccess.GetAllRestaurants();
        }

        public static RestaurantsDTO GetRestaurantById(int id)
        {
            if (id <= 0)
                return null;

            return RestaurantsDataAccess.GetRestaurantById(id);
        }

        public static int AddRestaurant(RestaurantsDTO r)
        {
            if (r == null)
                return -1;

            // Business Rules
            if (string.IsNullOrEmpty(r.Restaurant_Name) ||
                string.IsNullOrEmpty(r.Phone))
                return -1;

            if (r.Owner_Id <= 0)
                return -1;

            // default values
            r.Is_Open = true;

            return RestaurantsDataAccess.AddRestaurant(r);
        }

        public static bool UpdateRestaurant(RestaurantsDTO r)
        {
            if (r == null || r.Restaurant_Id <= 0)
                return false;

            if (string.IsNullOrEmpty(r.Restaurant_Name))
                return false;

            return RestaurantsDataAccess.UpdateRestaurant(r);
        }

        public static bool DeleteRestaurant(int id)
        {
            if (id <= 0)
                return false;

            return RestaurantsDataAccess.DeleteRestaurant(id);
        }

        public static bool ChangeRestaurantStatus(int restaurantId, bool isOpen)
        {
            var r = RestaurantsDataAccess.GetRestaurantById(restaurantId);

            if (r == null)
                return false;

            r.Is_Open = isOpen;

            return RestaurantsDataAccess.UpdateRestaurant(r);
        }
    }
}