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
        public frmInvMaint()
        {
            InitializeComponent();
        }

        private List<InvItem> invItems = null;

        // Nirupama Poojari
        private void frmInvMaint_Load(object sender, EventArgs e)
        {
            invItems = InvItemDB.GetItems();
            LoadComboBox();
            FillItemListBox();
        }

        // Nirupama Poojari
        private void LoadComboBox()
        {
            cboFilterBy.DataSource = new string[] {
                "All", "Under $10", "$10 to $50", "Over $50"
            };
        }

        // Nirupama Poojari
        private void FillItemListBox()
        { 
            lstItems.Items.Clear();
            
            string filter = cboFilterBy.SelectedValue.ToString();
            IEnumerable<InvItem> filteredItems = null;

            // add items to the filteredItems collection based on FilterBy value

            // change code to loop the filteredItems collection
            if (filter == "Under $10")
            {
                filteredItems = invItems
                    .Where(item => item.Price < 10)
                    .OrderBy(item => item.Description);
            }
            else if (filter == "$10 to $50")
            {
                filteredItems = invItems
                    .Where(item => item.Price >= 10 && item.Price <= 50)
                    .OrderBy(item => item.Description);
            }
            else if (filter == "Over $50")
            {
                filteredItems = invItems
                    .Where(item => item.Price > 50)
                    .OrderBy(item => item.Description);
            }
            else // "All"
            {
                filteredItems = invItems
                    .OrderBy(item => item.Description);
            }

            foreach (InvItem item in filteredItems)
            {
                lstItems.Items.Add(item.DisplayText);
            }
        }

        // Nirupama Poojari
        private void btnAdd_Click(object sender, EventArgs e)
        {
            frmNewItem newItemForm = new frmNewItem();
            InvItem invItem = newItemForm.GetNewItem();
            if (invItem != null)
            {
                invItems.Add(invItem);
                InvItemDB.SaveItems(invItems);
                FillItemListBox();
            }
        }

        // Nirupama Poojari
        private void btnDelete_Click(object sender, EventArgs e)
        {
            int i = lstItems.SelectedIndex;
            if (i != -1)
            {
                string selectedDisplayText = lstItems.Items[i].ToString();

                InvItem invItem = invItems
                    .FirstOrDefault(item => item.DisplayText == selectedDisplayText);

                if (invItem != null)
                {
                    string message = $"Are you sure you want to delete {invItem.Description}?";
                    DialogResult button = MessageBox.Show(message, "Confirm Delete", MessageBoxButtons.YesNo);
                    if (button == DialogResult.Yes)
                    {
                        invItems.Remove(invItem);
                        InvItemDB.SaveItems(invItems);
                        FillItemListBox();
                    }
                }
            }
        }

        // Nirupama Poojari
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Nirupama Poojari
        private void cboFilterBy_SelectedIndexChanged(object sender, EventArgs e)
        {
            FillItemListBox();
        }
    }
}
