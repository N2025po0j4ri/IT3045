using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace InventoryMaintenance
{
    /// <summary>
    /// The InvItem class represents an inventory item with properties for item number,
    /// description, and price. This class demonstrates encapsulation by providing 
    /// public properties to access the data while keeping the implementation details hidden.
    /// </summary>
    public class InvItem
    {
        // Properties
        public int ItemNo { get; set; }
        public string Description { get; set; }
        public decimal Price { get; set; }

        // Default constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="InvItem"/> class.
        /// This default constructor sets the item number to 0, description to an empty string,
        /// and price to 0. This allows for the creation of an InvItem object without 
        /// specifying any initial values.
        /// </summary>
        public InvItem()
        {
            ItemNo = 0;
            Description = "";
            Price = 0m;
        }

        // Parameterized constructor

        /// <summary>
        /// Initializes a new instance of the <see cref="InvItem"/> class with specified values.
        /// This parameterized constructor allows for the creation of an InvItem object with 
        /// a specific item number, description, and price.
        /// </summary>
        /// <param name="itemNo">The item number of the inventory item.</param>
        /// <param name="description">The description of the inventory item.</param>
        /// <param name="price">The price of the inventory item.</param>
        public InvItem(int itemNo, string description, decimal price)
        {
            ItemNo = itemNo;
            Description = description;
            Price = price;
        }

        // Method to return display text

        // Nirupama Poojari
        /// <summary>
        /// Returns a formatted string representation of the inventory item.
        /// This method provides a way to display the item number, description, 
        /// and price in a readable format.
        /// </summary>
        /// <returns>A string that represents the inventory item.</returns>
        public string GetDisplayText()
        {
            return $"{ItemNo,-10} {Description} (${Price:F2})";
        }
    }
}
