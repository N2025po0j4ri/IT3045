using System;
using static System.ComponentModel.Design.ObjectSelectorEditor;

namespace LunchOrder
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.RadioButton rdoHamburger;
        private System.Windows.Forms.RadioButton rdoPizza;
        private System.Windows.Forms.RadioButton rdoSalad;
        private System.Windows.Forms.CheckBox chkLettuceTomatoOnion;
        private System.Windows.Forms.CheckBox chkKetchupMustardMayo;
        private System.Windows.Forms.CheckBox chkFrenchFries;

        //Method to clear selection
        private void ClearTotals()
        {
            txtSubtotal.Text = string.Empty;
            txtSalesTax.Text = string.Empty;
            txtOrderTotal.Text = string.Empty;
        }
        //Clears addon selection
        private void ClearAddOns()
        {
            chkLettuceTomatoOnion.Checked = false;
            chkKetchupMustardMayo.Checked = false;
            chkFrenchFries.Checked = false;
        }
        // Author: Nirupama Poojari
        // Event handler for when a main course radio button is checked.
        // Updates the Add-on group box text and add-on check box labels,
        // clears selected add-ons and resets the order totals.
        private void MainCourse_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoHamburger.Checked)
            {
                gbxAddOns.Text = "Add-on Items ($.75/each)";
                chkLettuceTomatoOnion.Text = "Lettuce, tomato, and onion";
                chkKetchupMustardMayo.Text = "Ketchup, mustard, and mayo";
                chkFrenchFries.Text = "French fries";
            }
            else if (rdoPizza.Checked)
            {
                gbxAddOns.Text = "Add-on Items ($.50/each)";
                chkLettuceTomatoOnion.Text = "Pepperoni";
                chkKetchupMustardMayo.Text = "Sausage";
                chkFrenchFries.Text = "Olives";
            }
            else if (rdoSalad.Checked)
            {
                gbxAddOns.Text = "Add-on Items ($.25/each)";
                chkLettuceTomatoOnion.Text = "Croutons";
                chkKetchupMustardMayo.Text = "Bacon bits";
                chkFrenchFries.Text = "Bread sticks";
            }

            ClearAddOns();
            ClearTotals();
        }
        // Author: Nirupama Poojari
        // Event handler for when an add-on check box is checked or unchecked.
        // Clears the order totals to prompt recalculation.
        private void AddOn_CheckedChanged(object sender, EventArgs e)
        {
            ClearTotals();
        }

        // Author: Nirupama Poojari
        // Event handler for when the Place Order button is clicked.
        // Calculates subtotal, tax, and total based on selected main course and add-ons,
        // then displays these values in the corresponding text boxes.
        private void btnPlaceOrder_Click(object sender, EventArgs e)
        {
            decimal mainCoursePrice = 0m;
            decimal addOnPrice = 0m;
            decimal taxRate = 0.0775m;

            int addOnCount = 0;
            if (chkLettuceTomatoOnion.Checked) addOnCount++;
            if (chkKetchupMustardMayo.Checked) addOnCount++;
            if (chkFrenchFries.Checked) addOnCount++;

            if (rdoHamburger.Checked)
            {
                mainCoursePrice = 6.95m;
                addOnPrice = 0.75m * addOnCount;
            }
            else if (rdoPizza.Checked)
            {
                mainCoursePrice = 5.95m;
                addOnPrice = 0.50m * addOnCount;
            }
            else if (rdoSalad.Checked)
            {
                mainCoursePrice = 4.95m;
                addOnPrice = 0.25m * addOnCount;
            }

            decimal subtotal = mainCoursePrice + addOnPrice;
            decimal tax = subtotal * taxRate;
            decimal total = subtotal + tax;

            txtSubtotal.Text = subtotal.ToString("c");
            txtSalesTax.Text = tax.ToString("c");
            txtOrderTotal.Text = total.ToString("c");
        }

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.gbxMainCourse = new System.Windows.Forms.GroupBox();
            this.rdoHamburger = new System.Windows.Forms.RadioButton();
            this.rdoPizza = new System.Windows.Forms.RadioButton();
            this.rdoSalad = new System.Windows.Forms.RadioButton();
            this.gbxAddOns = new System.Windows.Forms.GroupBox();
            this.chkLettuceTomatoOnion = new System.Windows.Forms.CheckBox();
            this.chkKetchupMustardMayo = new System.Windows.Forms.CheckBox();
            this.chkFrenchFries = new System.Windows.Forms.CheckBox();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtOrderTotal = new System.Windows.Forms.TextBox();
            this.label3 = new System.Windows.Forms.Label();
            this.txtSalesTax = new System.Windows.Forms.TextBox();
            this.label2 = new System.Windows.Forms.Label();
            this.txtSubtotal = new System.Windows.Forms.TextBox();
            this.label1 = new System.Windows.Forms.Label();
            this.btnPlaceOrder = new System.Windows.Forms.Button();
            this.btnExit = new System.Windows.Forms.Button();

            this.gbxMainCourse.SuspendLayout();
            this.gbxAddOns.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.SuspendLayout();

            // gbxMainCourse
            this.gbxMainCourse.Controls.Add(this.rdoHamburger);
            this.gbxMainCourse.Controls.Add(this.rdoPizza);
            this.gbxMainCourse.Controls.Add(this.rdoSalad);
            this.gbxMainCourse.Location = new System.Drawing.Point(34, 17);
            this.gbxMainCourse.Name = "gbxMainCourse";
            this.gbxMainCourse.Size = new System.Drawing.Size(194, 110);
            this.gbxMainCourse.TabIndex = 0;
            this.gbxMainCourse.TabStop = false;
            this.gbxMainCourse.Text = "Main Course";

            // rdoHamburger
            this.rdoHamburger.AutoSize = true;
            this.rdoHamburger.Location = new System.Drawing.Point(10, 20);
            this.rdoHamburger.Name = "rdoHamburger";
            this.rdoHamburger.Size = new System.Drawing.Size(122, 19);
            this.rdoHamburger.TabIndex = 0;
            this.rdoHamburger.TabStop = true;
            this.rdoHamburger.Text = "Hamburger - $6.95";
            this.rdoHamburger.UseVisualStyleBackColor = true;

            // rdoPizza
            this.rdoPizza.AutoSize = true;
            this.rdoPizza.Location = new System.Drawing.Point(10, 45);
            this.rdoPizza.Name = "rdoPizza";
            this.rdoPizza.Size = new System.Drawing.Size(105, 19);
            this.rdoPizza.TabIndex = 1;
            this.rdoPizza.TabStop = true;
            this.rdoPizza.Text = "Pizza - $5.95";
            this.rdoPizza.UseVisualStyleBackColor = true;

            // rdoSalad
            this.rdoSalad.AutoSize = true;
            this.rdoSalad.Location = new System.Drawing.Point(10, 70);
            this.rdoSalad.Name = "rdoSalad";
            this.rdoSalad.Size = new System.Drawing.Size(104, 19);
            this.rdoSalad.TabIndex = 2;
            this.rdoSalad.TabStop = true;
            this.rdoSalad.Text = "Salad - $4.95";
            this.rdoSalad.UseVisualStyleBackColor = true;

            // gbxAddOns
            this.gbxAddOns.Controls.Add(this.chkLettuceTomatoOnion);
            this.gbxAddOns.Controls.Add(this.chkKetchupMustardMayo);
            this.gbxAddOns.Controls.Add(this.chkFrenchFries);
            this.gbxAddOns.Location = new System.Drawing.Point(247, 17);
            this.gbxAddOns.Name = "gbxAddOns";
            this.gbxAddOns.Size = new System.Drawing.Size(194, 110); // Adjusted width
            this.gbxAddOns.TabIndex = 1;
            this.gbxAddOns.TabStop = false;
            this.gbxAddOns.Text = "Add-on Items ($.75/each)";

            // chkLettuceTomatoOnion
            this.chkLettuceTomatoOnion.AutoSize = true;
            this.chkLettuceTomatoOnion.Location = new System.Drawing.Point(10, 20);
            this.chkLettuceTomatoOnion.Name = "chkLettuceTomatoOnion";
            this.chkLettuceTomatoOnion.Size = new System.Drawing.Size(160, 19);
            this.chkLettuceTomatoOnion.TabIndex = 0;
            this.chkLettuceTomatoOnion.Text = "Lettuce, tomato, and onion";
            this.chkLettuceTomatoOnion.UseVisualStyleBackColor = true;

            // chkKetchupMustardMayo
            this.chkKetchupMustardMayo.AutoSize = true;
            this.chkKetchupMustardMayo.Location = new System.Drawing.Point(10, 45);
            this.chkKetchupMustardMayo.Name = "chkKetchupMustardMayo";
            this.chkKetchupMustardMayo.Size = new System.Drawing.Size(154, 19);
            this.chkKetchupMustardMayo.TabIndex = 1;
            this.chkKetchupMustardMayo.Text = "Ketchup, mustard, mayo";
            this.chkKetchupMustardMayo.UseVisualStyleBackColor = true;

            // chkFrenchFries
            this.chkFrenchFries.AutoSize = true;
            this.chkFrenchFries.Location = new System.Drawing.Point(10, 70);
            this.chkFrenchFries.Name = "chkFrenchFries";
            this.chkFrenchFries.Size = new System.Drawing.Size(90, 19);
            this.chkFrenchFries.TabIndex = 2;
            this.chkFrenchFries.Text = "French Fries";
            this.chkFrenchFries.UseVisualStyleBackColor = true;

            // groupBox2
            this.groupBox2.Controls.Add(this.txtOrderTotal);
            this.groupBox2.Controls.Add(this.label3);
            this.groupBox2.Controls.Add(this.txtSalesTax);
            this.groupBox2.Controls.Add(this.label2);
            this.groupBox2.Controls.Add(this.txtSubtotal);
            this.groupBox2.Controls.Add(this.label1);
            this.groupBox2.Location = new System.Drawing.Point(34, 133);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(260, 115);
            this.groupBox2.TabIndex = 2;
            this.groupBox2.TabStop = false;
            this.groupBox2.Text = "Order Total";

            // txtOrderTotal
            this.txtOrderTotal.Location = new System.Drawing.Point(112, 76);
            this.txtOrderTotal.Name = "txtOrderTotal";
            this.txtOrderTotal.ReadOnly = true;
            this.txtOrderTotal.Size = new System.Drawing.Size(106, 23);
            this.txtOrderTotal.TabIndex = 5;
            this.txtOrderTotal.TabStop = false;

            // label3
            this.label3.AutoSize = true;
            this.label3.Location = new System.Drawing.Point(28, 79);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(68, 15);
            this.label3.TabIndex = 4;
            this.label3.Text = "Order Total:";

            // txtSalesTax
            this.txtSalesTax.Location = new System.Drawing.Point(112, 50);
            this.txtSalesTax.Name = "txtSalesTax";
            this.txtSalesTax.ReadOnly = true;
            this.txtSalesTax.Size = new System.Drawing.Size(106, 23);
            this.txtSalesTax.TabIndex = 3;
            this.txtSalesTax.TabStop = false;

            // label2
            this.label2.AutoSize = true;
            this.label2.Location = new System.Drawing.Point(28, 53);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(69, 15);
            this.label2.TabIndex = 2;
            this.label2.Text = "Tax (7.75%):";

            // txtSubtotal
            this.txtSubtotal.Location = new System.Drawing.Point(112, 23);
            this.txtSubtotal.Name = "txtSubtotal";
            this.txtSubtotal.ReadOnly = true;
            this.txtSubtotal.Size = new System.Drawing.Size(106, 23);
            this.txtSubtotal.TabIndex = 1;
            this.txtSubtotal.TabStop = false;

            // label1
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(43, 26);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(54, 15);
            this.label1.TabIndex = 0;
            this.label1.Text = "Subtotal:";

            // btnPlaceOrder
            this.btnPlaceOrder.Location = new System.Drawing.Point(320, 143);
            this.btnPlaceOrder.Name = "btnPlaceOrder";
            this.btnPlaceOrder.Size = new System.Drawing.Size(100, 25);
            this.btnPlaceOrder.TabIndex = 3;
            this.btnPlaceOrder.Text = "Place &Order";
            this.btnPlaceOrder.UseVisualStyleBackColor = true;

            // btnExit
            this.btnExit.Location = new System.Drawing.Point(320, 222);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(100, 25);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "E&xit";
            this.btnExit.UseVisualStyleBackColor = true;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);

            // Form1
            this.AcceptButton = this.btnPlaceOrder;
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.CancelButton = this.btnExit;
            this.ClientSize = new System.Drawing.Size(450, 274);
            this.Controls.Add(this.gbxAddOns);
            this.Controls.Add(this.btnExit);
            this.Controls.Add(this.btnPlaceOrder);
            this.Controls.Add(this.groupBox2);
            this.Controls.Add(this.gbxMainCourse);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Nirupama Poojari Lunch Order Form";
            this.gbxMainCourse.ResumeLayout(false);
            this.gbxMainCourse.PerformLayout();
            this.gbxAddOns.ResumeLayout(false);
            this.gbxAddOns.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.ResumeLayout(false);

            // Set default selected radio button
            this.rdoHamburger.Checked = true;

            // Wire up radio button CheckedChanged events
            this.rdoHamburger.CheckedChanged += new System.EventHandler(this.MainCourse_CheckedChanged);
            this.rdoPizza.CheckedChanged += new System.EventHandler(this.MainCourse_CheckedChanged);
            this.rdoSalad.CheckedChanged += new System.EventHandler(this.MainCourse_CheckedChanged);

            // Wire up checkbox CheckedChanged events
            this.chkLettuceTomatoOnion.CheckedChanged += new System.EventHandler(this.AddOn_CheckedChanged);
            this.chkKetchupMustardMayo.CheckedChanged += new System.EventHandler(this.AddOn_CheckedChanged);
            this.chkFrenchFries.CheckedChanged += new System.EventHandler(this.AddOn_CheckedChanged);

            // Wire up Place Order button click event
            this.btnPlaceOrder.Click += new System.EventHandler(this.btnPlaceOrder_Click);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbxAddOns;
        private System.Windows.Forms.GroupBox gbxMainCourse;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtOrderTotal;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtSalesTax;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.TextBox txtSubtotal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Button btnPlaceOrder;
        private System.Windows.Forms.Button btnExit;
    }
}
