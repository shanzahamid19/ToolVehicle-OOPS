using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment
{
    internal class HeavyVehicle : ToolVehicle
    {
        public HeavyVehicle(int id, string regNo, string model,
                        string brand, decimal price)
        : base(id, regNo, model, brand, price, "Heavy Vehicle")
        {
        }

        public override void PayTax()
        {
            decimal tax = 4;

            TotalTaxCollected += tax;
            TotalTaxPayingVehicles++;
            HeavyVehicle truck2 = new HeavyVehicle(4, "TRK-111", "Hino", "Hino", 12000000);
            truck2.PayTax();
            Console.WriteLine($"Heavy Vehicle Tax Paid = ${tax}");
        }   
    }
}
