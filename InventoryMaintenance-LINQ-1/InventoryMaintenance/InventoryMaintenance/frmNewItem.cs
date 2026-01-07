using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;

namespace InventoryMaintenance
{
    public partial class frmNewItem : Form
    {
        public frmNewItem()
        {
            InitializeComponent();
        }

        private InvItem invItem = null;

        // Nirupama Poojari
        public InvItem GetNewItem()
        {
            this.ShowDialog();
            return invItem;
        }
        
        // Nirupama Poojari
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (IsValidData())
            {
                invItem = new InvItem(
                    Convert.ToInt32(txtItemNo.Text),
                    txtDescription.Text,
                    Convert.ToDecimal(txtPrice.Text)
                );
                this.Close();
            }
        }

        //Nirupama Poojari
        private bool IsValidData()
        {
            return Validator.IsPresent(txtItemNo) &&
                   Validator.IsInt32(txtItemNo) &&
                   Validator.IsPresent(txtDescription) &&
                   Validator.IsPresent(txtPrice) &&
                   Validator.IsDecimal(txtPrice);
        }

        //Nirupama Poojari
        private void btnCancel_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Nirupama Poojari
        private void frmNewItem_Load(object sender, EventArgs e)
        {

        }
    }
}
