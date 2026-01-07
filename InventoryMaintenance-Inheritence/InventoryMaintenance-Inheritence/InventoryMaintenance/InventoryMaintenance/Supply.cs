using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryMaintenance
{
    public class Supply : InvItem
    {
        public string Manufacturer { get; set; }

        // Default constructor
        public Supply()
        {
        }

        // 4-parameter constructor
        public Supply(int itemNo, string description, decimal price, string manufacturer)
            : base() // Optional since base has default constructor
        {
            this.ItemNo = itemNo;
            this.Description = description;
            this.Price = price;
            this.Manufacturer = manufacturer;
        }

        // Override GetDisplayText to include Manufacturer before Description
        public override string GetDisplayText()
        {
            return $"{ItemNo} {Manufacturer} {Description} ({Price:C})";
        }
    }
}
