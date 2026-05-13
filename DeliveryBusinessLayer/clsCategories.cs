using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsCategoriesBus
    {
        public static List<CategoriesDTO> GetAllCategories()
        {
            return CategoriesDataAccess.GetAllCategories();
        }

        public static CategoriesDTO GetCategoryById(int id)
        {
            if (id <= 0)
                return null;

            return CategoriesDataAccess.GetCategoryById(id);
        }

        public static int AddCategory(CategoriesDTO c)
        {
            if (c == null)
                return -1;

            if (string.IsNullOrEmpty(c.Category_Name))
                return -1;

            return CategoriesDataAccess.AddCategory(c);
        }

        public static bool UpdateCategory(CategoriesDTO c)
        {
            if (c == null || c.Category_Id <= 0)
                return false;

            if (string.IsNullOrEmpty(c.Category_Name))
                return false;

            return CategoriesDataAccess.UpdateCategory(c);
        }

        public static bool DeleteCategory(int id)
        {
            if (id <= 0)
                return false;

            return CategoriesDataAccess.DeleteCategory(id);
        }

        public static List<CategoriesDTO> SearchByName(string name)
        {
            var all = CategoriesDataAccess.GetAllCategories();

            List<CategoriesDTO> result = new List<CategoriesDTO>();

            foreach (var c in all)
            {
                if (!string.IsNullOrEmpty(c.Category_Name) &&
                    c.Category_Name.ToLower().Contains(name.ToLower()))
                {
                    result.Add(c);
                }
            }

            return result;
        }
    }
}