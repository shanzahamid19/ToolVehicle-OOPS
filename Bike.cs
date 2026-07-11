using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class Bike: ToolVehicle
    {
        public Bike(int id, string regNo, string model,
               string brand, decimal price)
       : base(id, regNo, model, brand, price, "Bike")
        {
        }

        public override void PayTax()
        {
            decimal tax = 1;

            TotalTaxCollected += tax;
            TotalTaxPayingVehicles++;

            Console.WriteLine($"Bike Tax Paid = ${tax}");
        }
    }
}
