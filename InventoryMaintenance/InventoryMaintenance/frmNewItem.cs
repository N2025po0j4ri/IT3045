using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using System.Windows.Forms.VisualStyles;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace InventoryMaintenance
{
    public partial class frmNewItem : Form
    {
        // Nirupama Poojari
        /// <summary>
        /// Initializes a new instance of the <see cref="frmNewItem"/> class.
        /// This constructor sets up the form and its components for creating a new inventory item.
        /// </summary>
        public frmNewItem()
        {
            InitializeComponent();
        }

        // Add a statement here that declares the inventory item.

        InvItem newItem;

        // Nirupama Poojari
        /// <summary>
        /// Gets the newly created inventory item.
        /// This method returns the instance of the new item created in the form.
        /// </summary>
        /// <returns>An instance of <see cref="InvItem"/> representing the new item.</returns>
        public InvItem GetNewItem()
        {
            return newItem;
        }

        // Nirupama Poojari
        /// <summary>
        /// Event handler for the Save button click event.
        /// This method validates the input data, creates a new inventory item,
        /// and closes the form if the data is valid.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                // Add code here that creates a new item
                // and closes the form.
                decimal number = 0m;
                int itemNo = int.Parse(txtItemNo.Text);
                Decimal.TryParse(txtPrice.Text, out number);
                number = decimal.Parse(txtPrice.Text);

                newItem = new InvItem(Int32.Parse(txtItemNo.Text), txtDescription.Text, number);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        // Nirupama Poojari
        /// <summary>
        /// Validates the input data in the form fields.
        /// This method checks if the required fields are filled and if the data types are correct.
        /// </summary>
        /// <returns><c>true</c> if all data is valid; otherwise, <c>false</c>.</returns>
        private bool IsValidData()
        {
            return Validator.IsPresent(txtItemNo) &&
                   Validator.IsInt32(txtItemNo) &&
                   Validator.IsPresent(txtDescription) &&
                   Validator.IsPresent(txtPrice) &&
                   Validator.IsDecimal(txtPrice);
        }

        // Nirupama Poojari
        /// <summary>
        /// Event handler for the Cancel button click event.
        /// This method closes the form without saving any data.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
