using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsRolesBus
    {
        public static List<RolesDTO> GetAllRoles()
        {
            return RolesDataAccess.GetAllRoles();
        }

        public static RolesDTO GetRoleById(int id)
        {
            if (id <= 0)
                return null;

            return RolesDataAccess.GetRoleById(id);
        }

        public static int AddRole(RolesDTO role)
        {
            if (role == null)
                return -1;

            if (string.IsNullOrEmpty(role.Role_Name))
                return -1;

            // Business Rule: منع التكرار (اختياري)
            var existing = RolesDataAccess.GetAllRoles();
            foreach (var r in existing)
            {
                if (r.Role_Name == role.Role_Name)
                    return -1;
            }

            return RolesDataAccess.AddRole(role);
        }

        public static bool UpdateRole(RolesDTO role)
        {
            if (role == null || role.Role_Id <= 0)
                return false;

            if (string.IsNullOrEmpty(role.Role_Name))
                return false;

            return RolesDataAccess.UpdateRole(role);
        }

        public static bool DeleteRole(int id)
        {
            if (id <= 0)
                return false;

            // (اختياري) منع حذف Role مستخدم حالياً
            return RolesDataAccess.DeleteRole(id);
        }
    }
}