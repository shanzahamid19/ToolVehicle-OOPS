using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class car: ToolVehicle
    {
        public car(int id, string regNo, string model,
               string brand, decimal price)
        : base(id, regNo, model, brand, price, "Car")
        {
        }

        public override void PayTax()
        {
            decimal tax = 2;

            TotalTaxCollected += tax;
            TotalTaxPayingVehicles++;

            Console.WriteLine($"Car Tax Paid = ${tax}");
        }
    }
}
