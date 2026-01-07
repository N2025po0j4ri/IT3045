using Microsoft.EntityFrameworkCore;
using OrderDetailsMaintenance.Models.DataLayer;
using System;
using System.Linq;
using System.Windows.Forms;

namespace OrderDetailsMaintenance
{
    public partial class frmCustomerMaintenance : Form
    {
        private NorthwindContext _context;
        private Customers _customers;
        public frmCustomerMaintenance()
        {
            InitializeComponent();
        }

        // Nirupama Poojari
        private void frmCustomerMaintenance_Load(object sender, EventArgs e)
        {
            try
            {
                _context = new NorthwindContext();

                // Get first customer (safely)
                _customers = _context.Customers.FirstOrDefault();

                if (_customers != null)
                {
                    // Safely extract fields, allowing for null values
                    string customerName = _customers.ContactName ?? "[No name]";
                    string customerId = _customers.CustomerId ?? "[No ID]";
                    string company = _customers.CompanyName ?? "[No Company]";
                    string region = _customers.Region ?? "[No Region]";
                    string city = _customers.City ?? "[No City]";

                    MessageBox.Show(
                        $"Customer ID: {customerId}\n" +
                        $"Customer Name: {customerName}\n" +
                        $"Company: {company}\n" +
                        $"Region: {region}\n" +
                        $"City: {city}",
                        "Customer Info");
                }
                else
                {
                    MessageBox.Show("No customer records found.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Load error:\n" + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        
        // Nirupama Poojari
        private void btnFind_Click(object sender, EventArgs e)
        {
            string customerId = txtCustomerId.Text.Trim().ToUpper(); // Normalize input to uppercase

            if (string.IsNullOrWhiteSpace(customerId))
            {
                MessageBox.Show("Please enter a Customer ID.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new NorthwindContext())
                {
                    //var customer = context.Customers.Where(c => c.CustomerId.ToUpper() == customerId);
                    // Force uppercase on both sides to avoid case sensitivity issues
                    /*var customer = context.Customers
                                          .AsNoTracking()
                                          .SingleOrDefault(c => c.CustomerId.ToUpper() == customerId); */
                    var customer = context.Customers
                                          .AsNoTracking()
                                          .SingleOrDefault(c => c.CustomerId != null && c.CustomerId == customerId);


                    if (customer != null)
                    {
                        txtContact.Text = customer.ContactName ?? "";
                        txtAddress.Text = customer.Address ?? "";
                        txtCity.Text = customer.City ?? "";
                        txtCountry.Text = customer.Country ?? "";
                    }
                    else
                    {
                        MessageBox.Show($"Customer ID '{customerId}' not found.", "Not Found", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        txtContact.Clear();
                        txtAddress.Clear();
                        txtCity.Clear();
                        txtCountry.Clear();
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while finding the customer: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nirupama Poojari
        private void btnExit_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        // Nirupama Poojari
        private void btnSave_Click(object sender, EventArgs e)
        {
            string customerId = txtCustomerId.Text.Trim();

            if (string.IsNullOrWhiteSpace(customerId))
            {
                MessageBox.Show("Customer ID cannot be empty.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (customerId.Length > 5)
            {
                MessageBox.Show("Customer ID cannot be longer than 5 characters.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrWhiteSpace(txtContact.Text) ||
                string.IsNullOrWhiteSpace(txtAddress.Text) ||
                string.IsNullOrWhiteSpace(txtCity.Text) ||
                string.IsNullOrWhiteSpace(txtCountry.Text))
            {
                MessageBox.Show("Please fill in all required fields before saving.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (var context = new NorthwindContext())
                {
                    var customer = context.Customers.FirstOrDefault(c => c.CustomerId == customerId);

                    if (customer != null)
                    {
                        // Update existing customer (use null-safe assignments when reading later)
                        customer.ContactName = txtContact.Text.Trim();
                        customer.Address = txtAddress.Text.Trim();
                        customer.City = txtCity.Text.Trim();
                        customer.Country = txtCountry.Text.Trim();
                        customer.CompanyName = "Unknown"; // REQUIRED field; must not be null
                    }
                    else
                    {
                        var newCustomer = new Customers
                        {
                            CustomerId = customerId,
                            ContactName = txtContact.Text.Trim(),
                            Address = txtAddress.Text.Trim(),
                            City = txtCity.Text.Trim(),
                            Country = txtCountry.Text.Trim(),
                            CompanyName = "Unknown", // REQUIRED field
                            ContactTitle = null,
                            Region = null,
                            PostalCode = null,
                            Phone = null,
                            Fax = null
                        };

                        context.Customers.Add(newCustomer);
                    }

                    context.SaveChanges();
                    MessageBox.Show("Customer saved successfully.", "Success",
                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"An error occurred while saving: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

    }
}