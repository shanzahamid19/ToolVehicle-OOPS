using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.ConstrainedExecution;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
     class Program
    {
   
        static void Main(string[] args)
        {
            car car1 = new car(1, "ABC-123", "Civic", "Honda", 5000000);
            Bike bike1 = new Bike(2, "XYZ-456", "YBR", "Yamaha", 300000);
            HeavyVehicle truck1 = new HeavyVehicle(3, "TRK-789", "FH16", "Volvo", 15000000);

            car1.PayTax();
            bike1.PayTax();

            truck1.PassWithoutPaying();

            Console.WriteLine("\n------ REPORT ------");

            Console.WriteLine("Total Vehicles = " +
                              ToolVehicle.TotalVehicles);

            Console.WriteLine("Tax Paying Vehicles = " +
                              ToolVehicle.TotalTaxPayingVehicles);

            Console.WriteLine("Non Tax Paying Vehicles = " +
                              ToolVehicle.TotalNonTaxPayingVehicles);

            Console.WriteLine("Total Tax Collected = $" +
                              ToolVehicle.TotalTaxCollected);
        }
    }
}
