using System;
using System.Collections.Generic;
using System.Windows.Forms;
using Car_sale.Forms.Model;
using Car_sale.service;

namespace Car_sale.Forms
{
    public partial class CustomerForm : Form
    {
        private readonly CustomerService customerService = new CustomerService();
        private int selectedCustomerId = 0;

        public CustomerForm()
        {
            InitializeComponent();
            this.Load += CustomerForm_Load;
            this.btnAdd.Click += btnAdd_Click;
            this.btnUpdate.Click += btnUpdate_Click;
            this.btnDelete.Click += btnDelete_Click;
            this.dgvCustomers.CellClick += dgvCustomers_CellClick;
        }

        private void CustomerForm_Load(object sender, EventArgs e)
        {
            LoadCustomers();
            ClearFields();
        }

        private void LoadCustomers()
        {
            List<Customer> customers = customerService.GetAllCustomer();
            dgvCustomers.DataSource = null;
            dgvCustomers.DataSource = customers;

            if (dgvCustomers.Columns["FullName"] != null)
                dgvCustomers.Columns["FullName"].Visible = false;
        }

        private void ClearFields()
        {
            selectedCustomerId = 0;
            txtFirstName.Clear();
            txtLastName.Clear();
            txtEmail.Clear();

            TextBox phoneBox = this.Controls.Find("txtPhone", true).Length > 0
                ? this.Controls.Find("txtPhone", true)[0] as TextBox
                : null;
            if (phoneBox != null) phoneBox.Clear();

            TextBox cityBox = this.Controls.Find("txtCity", true).Length > 0
                ? this.Controls.Find("txtCity", true)[0] as TextBox
                : null;
            if (cityBox != null) cityBox.Clear();

            txtFirstName.Focus();
        }

        private string GetOptionalText(string controlName)
        {
            Control[] found = this.Controls.Find(controlName, true);
            if (found.Length > 0 && found[0] is TextBox tb)
                return tb.Text.Trim();
            return "";
        }

        private void SetOptionalText(string controlName, string value)
        {
            Control[] found = this.Controls.Find(controlName, true);
            if (found.Length > 0 && found[0] is TextBox tb)
                tb.Text = value ?? "";
        }

        private bool ValidateInput()
        {
            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First Name and Last Name are required.");
                return false;
            }
            return true;
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput()) return;

            Customer customer = new Customer
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = GetOptionalText("txtPhone"),
                City = GetOptionalText("txtCity")
            };

            if (customerService.Insert(customer))
            {
                MessageBox.Show("Customer added successfully.");
                LoadCustomers();
                ClearFields();
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer from the table to update.");
                return;
            }
            if (!ValidateInput()) return;

            Customer customer = new Customer
            {
                CustomerId = selectedCustomerId,
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Phone = GetOptionalText("txtPhone"),
                City = GetOptionalText("txtCity")
            };

            if (customerService.Update(customer))
            {
                MessageBox.Show("Customer updated successfully.");
                LoadCustomers();
                ClearFields();
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedCustomerId == 0)
            {
                MessageBox.Show("Please select a customer from the table to delete.");
                return;
            }

            DialogResult confirm = MessageBox.Show(
                "Are you sure you want to delete this customer?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (confirm == DialogResult.Yes && customerService.Delete(selectedCustomerId))
            {
                MessageBox.Show("Customer deleted successfully.");
                LoadCustomers();
                ClearFields();
            }
        }

        private void dgvCustomers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dgvCustomers.Rows[e.RowIndex].DataBoundItem is Customer customer)
            {
                selectedCustomerId = customer.CustomerId;
                txtFirstName.Text = customer.FirstName;
                txtLastName.Text = customer.LastName;
                txtEmail.Text = customer.Email;
                SetOptionalText("txtPhone", customer.Phone);
                SetOptionalText("txtCity", customer.City);
            }
        }
    }
}