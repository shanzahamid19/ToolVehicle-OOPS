using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    abstract class ToolVehicle
    {

        // Instance Properties
        public int VehicleID { get; set; }
        public string RegNo { get; set; }
        public string Model { get; set; }
        public string Brand { get; set; }
        public decimal BasePrice { get; set; }
        public string VehicleType { get; set; }

        // Static Properties
        public static int TotalVehicles = 0;
        public static int TotalTaxPayingVehicles = 0;
        public static int TotalNonTaxPayingVehicles = 0;
        public static decimal TotalTaxCollected = 0;

        // Constructor
        public ToolVehicle(int id, string regNo, string model,
                           string brand, decimal price, string type)
        {
            VehicleID = id;
            RegNo = regNo;
            Model = model;
            Brand = brand;
            BasePrice = price;
            VehicleType = type;

            TotalVehicles++;
        }

        // Abstract Method
        public abstract void PayTax();

        // Normal Method
        public void PassWithoutPaying()
        {
            TotalNonTaxPayingVehicles++;

            Console.WriteLine($"{VehicleType} ({RegNo}) passed without paying tax.");
        }
    }
}
