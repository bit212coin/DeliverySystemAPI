using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsUsersBus
    {
        public static List<UsersDTO> GetAllUsers()
        {
            return UsersDataAccess.GetAllUsers();
        }

        public static UsersDTO GetUserById(int id)
        {
            if (id <= 0)
                return null;

            return UsersDataAccess.GetUserById(id);
        }

        public static int AddUser(UsersDTO user)
        {
            if (user == null)
                return -1;

            // Business Rules
            if (string.IsNullOrEmpty(user.Email) ||
                string.IsNullOrEmpty(user.Password))
                return -1;

            user.Created_At = DateTime.Now;
            user.Is_Active = true;

            // هنا المفروض قبل الإضافة تعمل Hash (اختياري)
            // user.Password = HashPassword(user.Password);

            return UsersDataAccess.AddUser(user);
        }

        public static bool UpdateUser(UsersDTO user)
        {
            if (user == null || user.User_Id <= 0)
                return false;

            if (string.IsNullOrEmpty(user.Email))
                return false;

            // Business Rule: لا تسمح تعطيل مستخدم Admin (اختياري)
            // if (user.Role_Id == 1 && user.Is_Active == false) return false;

            return UsersDataAccess.UpdateUser(user);
        }

        public static bool DeleteUser(int id)
        {
            if (id <= 0)
                return false;

            return UsersDataAccess.DeleteUser(id);
        }

        public static UsersDTO Login(string email, string password)
        {
            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
                return null;

            var users = UsersDataAccess.GetAllUsers();

            foreach (var u in users)
            {
                if (u.Email == email &&
                    u.Password == password && // لاحقاً يصير Hash Compare
                    u.Is_Active)
                {
                    return u;
                }
            }

            return null;
        }

        public static bool ChangeStatus(int userId, bool isActive)
        {
            var user = UsersDataAccess.GetUserById(userId);

            if (user == null)
                return false;

            user.Is_Active = isActive;

            return UsersDataAccess.UpdateUser(user);
        }
    }
}