using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsMenuItemsBus
    {
        public static List<MenuItemsDTO> GetAllMenuItems()
        {
            return MenuItemsDataAccess.GetAllMenuItems();
        }

        public static MenuItemsDTO GetMenuItemById(int id)
        {
            if (id <= 0)
                return null;

            return MenuItemsDataAccess.GetMenuItemById(id);
        }

        public static int AddMenuItem(MenuItemsDTO item)
        {
            if (item == null)
                return -1;

            // Business Rules
            if (item.Restaurant_Id <= 0 || item.Category_Id <= 0)
                return -1;

            if (string.IsNullOrEmpty(item.Item_Name))
                return -1;

            if (item.Price < 0)
                return -1;

            // defaults
            item.Is_Available = true;

            if (item.Created_At == DateTime.MinValue)
                item.Created_At = DateTime.Now;

            return MenuItemsDataAccess.AddMenuItem(item);
        }

        public static bool UpdateMenuItem(MenuItemsDTO item)
        {
            if (item == null || item.Item_Id <= 0)
                return false;

            if (item.Price < 0)
                return false;

            if (string.IsNullOrEmpty(item.Item_Name))
                return false;

            return MenuItemsDataAccess.UpdateMenuItem(item);
        }

        public static bool DeleteMenuItem(int id)
        {
            if (id <= 0)
                return false;

            return MenuItemsDataAccess.DeleteMenuItem(id);
        }

        public static bool ChangeAvailability(int itemId, bool isAvailable)
        {
            var item = MenuItemsDataAccess.GetMenuItemById(itemId);

            if (item == null)
                return false;

            item.Is_Available = isAvailable;

            return MenuItemsDataAccess.UpdateMenuItem(item);
        }

        public static List<MenuItemsDTO> GetMenuByRestaurant(int restaurantId)
        {
            var allItems = MenuItemsDataAccess.GetAllMenuItems();

            List<MenuItemsDTO> result = new List<MenuItemsDTO>();

            foreach (var item in allItems)
            {
                if (item.Restaurant_Id == restaurantId && item.Is_Available)
                {
                    result.Add(item);
                }
            }

            return result;
        }
    }
}