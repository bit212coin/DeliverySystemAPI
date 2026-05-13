using DeliveryDataAccess;
using DeliveryDataAccsessLayer;
using System;
using System.Collections.Generic;

namespace DeliveryBusinessLayer
{
    public class clsDriversBus
    {
        public static List<DriversDTO> GetAllDrivers()
        {
            return DriversDataAccess.GetAllDrivers();
        }

        public static DriversDTO GetDriverById(int id)
        {
            if (id <= 0)
                return null;

            return DriversDataAccess.GetDriverById(id);
        }

        public static int AddDriver(DriversDTO d)
        {
            if (d == null)
                return -1;

            // Business Rules
            if (d.User_Id <= 0)
                return -1;

            if (string.IsNullOrEmpty(d.License_Number))
                return -1;

            // default values
            if (string.IsNullOrEmpty(d.Driver_Status))
                d.Driver_Status = "Offline";

            if (string.IsNullOrEmpty(d.Current_Location))
                d.Current_Location = "";

            return DriversDataAccess.AddDriver(d);
        }

        public static bool UpdateDriver(DriversDTO d)
        {
            if (d == null || d.Driver_Id <= 0)
                return false;

            if (string.IsNullOrEmpty(d.License_Number))
                return false;

            return DriversDataAccess.UpdateDriver(d);
        }

        public static bool DeleteDriver(int id)
        {
            if (id <= 0)
                return false;

            return DriversDataAccess.DeleteDriver(id);
        }

        public static bool ChangeDriverStatus(int driverId, string status)
        {
            var driver = DriversDataAccess.GetDriverById(driverId);

            if (driver == null)
                return false;

            if (status != "Available" &&
                status != "Busy" &&
                status != "Offline")
                return false;

            driver.Driver_Status = status;

            return DriversDataAccess.UpdateDriver(driver);
        }

        public static bool UpdateLocation(int driverId, string location)
        {
            var driver = DriversDataAccess.GetDriverById(driverId);

            if (driver == null)
                return false;

            driver.Current_Location = location;

            return DriversDataAccess.UpdateDriver(driver);
        }

        public static List<DriversDTO> GetAvailableDrivers()
        {
            var all = DriversDataAccess.GetAllDrivers();

            List<DriversDTO> available = new List<DriversDTO>();

            foreach (var d in all)
            {
                if (d.Driver_Status == "Available")
                    available.Add(d);
            }

            return available;
        }
    }
}