using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace InventoryMaintenance
{
    public partial class frmInvMaint : Form
    {
        // Nirupama Poojari
        /// <summary>
        /// Initializes a new instance of the <see cref="frmInvMaint"/> class.
        /// This constructor sets up the form and its components for creating a new inventory item.
        /// </summary>
        public frmInvMaint()
        {
            InitializeComponent();
        }

        // Add a statement here that declares the list of items.
        List<InvItem> invItems = InvItemDB.GetItems();

        // Nirupama Poojari
        /// <summary>
        /// Event handler for the form's Load event. 
        /// This method retrieves the list of inventory items and populates the item list box.
        /// </summary>
        private void frmInvMaint_Load(object sender, EventArgs e)
        {

            // Add a statement here that gets the list of items.
            List<InvItem> invItems = InvItemDB.GetItems();
            FillItemListBox();
        }

        // Nirupama Poojari
        /// <summary>
        /// Fills the item list box with the inventory items.
        /// This method clears the current items in the list box and loads it with 
        /// the items from the inventory.
        /// </summary>
        private void FillItemListBox()
        {
            lstItems.Items.Clear();
            // Add code here that loads the list box with the items in the list.
            List<InvItem> items = InvItemDB.GetItems();

            foreach (InvItem item in items)
            {
                lstItems.Items.Add(item.ItemNo + " " + item.Description + " " + item.Price);
            }
        }

        // Nirupama Poojari
        /// <summary>
        /// Event handler for the Add button click event.
        /// This method opens a new item form to create a new inventory item,
        /// adds the new item to the inventory list, saves the updated list,
        /// and refreshes the item list box.
        /// </summary>

        private void btnAdd_Click(object sender, EventArgs e)
        {
            // Add code here that creates an instance of the New Item form
            // and then gets a new item from that form.
            using (frmNewItem addForm = new frmNewItem())
            {
                if (addForm.ShowDialog() == DialogResult.OK)
                {
                    InvItem newItem = addForm.GetNewItem();
                    if (newItem != null)
                    {
                        invItems.Add(newItem);
                        InvItemDB.SaveItems(invItems);
                        FillItemListBox();
                    }
                }
            }
        }

        //Nirupama Poojari
        /// <summary>
        /// Event handler for the Delete button click event.
        /// This method confirms the deletion of the selected item,
        /// removes the item from the inventory list, saves the updated list,
        /// and refreshes the item list box.
        /// </summary>
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int i = lstItems.SelectedIndex;
            if (i != -1)
            {
                // Add code here that displays a dialog box to confirm
                // the deletion and then removes the item from the list,
                // saves the list of products, and refreshes the list box
                // if the deletion is confirmed.
                // Confirm deletion
                DialogResult result = MessageBox.Show("Are you sure you want to delete the selected item?",
                                                        "Confirm Delete",
                                                        MessageBoxButtons.YesNo,
                                                        MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    // Remove the selected item
                    invItems.RemoveAt(i);

                    // Save the updated list
                    InvItemDB.SaveItems(invItems);

                    // Refresh the list box
                    FillItemListBox();
                }
            }
            else
            {
                MessageBox.Show("Please select an item to delete.", "Delete Item", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            
        }

        // Nirupama Poojari
        /// <summary>
        /// Event handler for the Exit button click event.
        /// This method closes the inventory maintenance form when the Exit button is clicked.
        /// </summary>
        /// <param name="sender">The source of the event.</param>
        /// <param name="e">The event data.</param>
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
