using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsPaymentsBus
    {
        public static List<PaymentsDTO> GetAllPayments()
        {
            return PaymentsDataAccess.GetAllPayments();
        }

        public static PaymentsDTO GetPaymentById(int id)
        {
            if (id <= 0)
                return null;

            return PaymentsDataAccess.GetPaymentById(id);
        }

        public static int AddPayment(PaymentsDTO p)
        {
            if (p == null)
                return -1;

            // Business Rules
            if (p.Order_Id <= 0)
                return -1;

            if (string.IsNullOrEmpty(p.Payment_Method))
                return -1;

            // default values
            p.Payment_Status = "Pending";

            if (p.Payment_Date == DateTime.MinValue)
                p.Payment_Date = DateTime.Now;

            // Cash = بدون Transaction Id
            if (p.Payment_Method == "Cash")
                p.Transaction_Id = null;

            return PaymentsDataAccess.AddPayment(p);
        }

        public static bool UpdatePayment(PaymentsDTO p)
        {
            if (p == null || p.Payment_Id <= 0)
                return false;

            if (string.IsNullOrEmpty(p.Payment_Method))
                return false;

            if (p.Payment_Status != "Pending" &&
                p.Payment_Status != "Paid" &&
                p.Payment_Status != "Failed")
                return false;

            return PaymentsDataAccess.UpdatePayment(p);
        }

        public static bool DeletePayment(int id)
        {
            if (id <= 0)
                return false;

            return PaymentsDataAccess.DeletePayment(id);
        }

        public static bool MarkAsPaid(int paymentId, string transactionId = null)
        {
            var payment = PaymentsDataAccess.GetPaymentById(paymentId);

            if (payment == null)
                return false;

            payment.Payment_Status = "Paid";
            payment.Transaction_Id = transactionId;

            return PaymentsDataAccess.UpdatePayment(payment);
        }

        public static PaymentsDTO GetPaymentByOrderId(int orderId)
        {
            var payments = PaymentsDataAccess.GetAllPayments();

            foreach (var p in payments)
            {
                if (p.Order_Id == orderId)
                    return p;
            }

            return null;
        }
    }
}