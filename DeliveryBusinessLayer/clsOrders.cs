using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsOrdersBus
    {
        public static List<OrdersDTO> GetAllOrders()
        {
            return OrdersDataAccess.GetAllOrders();
        }

        public static OrdersDTO GetOrderById(int id)
        {
            if (id <= 0)
                return null;

            return OrdersDataAccess.GetOrderById(id);
        }

        public static int AddOrder(OrdersDTO o)
        {
            if (o == null)
                return -1;

            // Business Rules
            if (o.User_Id <= 0 || o.Restaurant_Id <= 0)
                return -1;

            if (string.IsNullOrEmpty(o.Delivery_Address))
                return -1;

            if (o.Total_Price < 0)
                return -1;

            // Default values
            o.Order_Status = "Pending";

            if (o.Order_Date == DateTime.MinValue)
                o.Order_Date = DateTime.Now;

            // Driver يبدأ null
            o.Driver_Id = null;

            return OrdersDataAccess.AddOrder(o);
        }

        public static bool UpdateOrder(OrdersDTO o)
        {
            if (o == null || o.Order_Id <= 0)
                return false;

            if (o.Total_Price < 0)
                return false;

            return OrdersDataAccess.UpdateOrder(o);
        }

        public static bool DeleteOrder(int id)
        {
            if (id <= 0)
                return false;

            return OrdersDataAccess.DeleteOrder(id);
        }

        public static bool ChangeOrderStatus(int orderId, string status)
        {
            var order = OrdersDataAccess.GetOrderById(orderId);

            if (order == null)
                return false;

            // allowed statuses
            if (status != "Pending" &&
                status != "OnTheWay" &&
                status != "Delivered" &&
                status != "Cancelled")
                return false;

            order.Order_Status = status;

            return OrdersDataAccess.UpdateOrder(order);
        }

        public static bool AssignDriver(int orderId, int driverId)
        {
            var order = OrdersDataAccess.GetOrderById(orderId);

            if (order == null)
                return false;

            if (driverId <= 0)
                return false;

            order.Driver_Id = driverId;
            order.Order_Status = "OnTheWay";

            return OrdersDataAccess.UpdateOrder(order);
        }

        public static decimal RecalculateTotal(int orderId)
        {
            var order = OrdersDataAccess.GetOrderById(orderId);

            if (order == null)
                return 0;

            // هنا لاحقاً تربطه مع OrderItems
            // حالياً يرجع الموجود بالداتابيس
            return order.Total_Price;
        }
    }
}