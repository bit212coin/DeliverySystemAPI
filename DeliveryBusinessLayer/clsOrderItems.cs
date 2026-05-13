using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsOrderItemsBus
    {
        public static List<OrderItemsDTO> GetAllOrderItems()
        {
            return OrderItemsDataAccess.GetAllOrderItems();
        }

        public static OrderItemsDTO GetOrderItemById(int id)
        {
            if (id <= 0)
                return null;

            return OrderItemsDataAccess.GetOrderItemById(id);
        }

        public static int AddOrderItem(OrderItemsDTO item)
        {
            if (item == null)
                return -1;

            if (item.Order_Id <= 0 || item.Item_Id <= 0)
                return -1;

            if (item.Quantity <= 0)
                item.Quantity = 1;

            if (item.Price < 0)
                return -1;

            if (string.IsNullOrEmpty(item.Item_Name_Snapshot))
                item.Item_Name_Snapshot = "Unknown Item";

            return OrderItemsDataAccess.AddOrderItem(item);
        }

        public static bool UpdateOrderItem(OrderItemsDTO item)
        {
            if (item == null || item.Order_Item_Id <= 0)
                return false;

            if (item.Quantity <= 0)
                return false;

            if (item.Price < 0)
                return false;

            return OrderItemsDataAccess.UpdateOrderItem(item);
        }

        public static bool DeleteOrderItem(int id)
        {
            if (id <= 0)
                return false;

            return OrderItemsDataAccess.DeleteOrderItem(id);
        }

        public static decimal CalculateOrderTotal(int orderId)
        {
            if (orderId <= 0)
                return 0;

            var items = OrderItemsDataAccess.GetAllOrderItems();

            decimal total = 0;

            foreach (var item in items)
            {
                if (item.Order_Id == orderId)
                {
                    total += item.Price * item.Quantity;
                }
            }

            return total;
        }

        public static int AddItemAndRecalculate(OrderItemsDTO item)
        {
            var id = AddOrderItem(item);

            if (id <= 0)
                return -1;

            // هنا تربطه مع Orders وتحدث السعر
            decimal newTotal = CalculateOrderTotal(item.Order_Id);

            var order = OrdersDataAccess.GetOrderById(item.Order_Id);

            if (order != null)
            {
                order.Total_Price = newTotal;
                OrdersDataAccess.UpdateOrder(order);
            }

            return id;
        }
    }
}