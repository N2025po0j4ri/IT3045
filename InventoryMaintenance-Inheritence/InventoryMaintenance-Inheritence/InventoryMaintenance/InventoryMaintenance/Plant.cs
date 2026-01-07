using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryMaintenance
{
    // The Plant class inherits from InvItem using the ":" syntax.
    // This means Plant is a specialized type of InvItem and gains all its properties and methods.
    public class Plant : InvItem
    {
        public string Size { get; set; }

        // Nirupama Poojari
        // Default constructor - initializes a Plant with default values
        public Plant()
        {
        }

        
        // Nirupama Poojari
        // 4-parameter constructor - sets all properties including inherited ones
        public Plant(int itemNo, string description, decimal price, string size)
            : base() // Calls default base constructor (optional here)
        {
            this.ItemNo = itemNo;
            this.Description = description;
            this.Price = price;
            this.Size = size;
        }

        
        // Nirupama Poojari
        // Overrides GetDisplayText to include Size before Description in the output
        public override string GetDisplayText()
        {
            return $"{ItemNo} {Size} {Description} ({Price:C})";
        }
    }
}

