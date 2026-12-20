using Car_sale.Forms.Model;
using Car_sale.Model;
using Car_sale.service;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;
using static System.Windows.Forms.AxHost;

namespace Car_sale.Forms
{
    public partial class OrderForm : Form
    {
        private readonly CustomerService CustomerService = new CustomerService();
        private readonly OrderService OrderService = new OrderService();
        private readonly StoreService StoreService = new StoreService();
        private readonly BrandService BrandService = new BrandService();

        private bool isLoadingCustomers = false;
        private bool isLoadingStores = false;
        private bool isLoadingStaff = false;

        private int selectedStoreId = 0;
        private int selectedBrandId = 0;
        private int selectedCategoryId = 0;
        private int selectedProductId = 0;

        public OrderForm()
        {
            InitializeComponent();
            this.Load += OrderForm_Load;
            rdbExitCustomer.CheckedChanged += CustomerMode_CheckedChanged;
            rdbNewCustomer.CheckedChanged += CustomerMode_CheckedChanged;
            cboSelectCustomer.SelectedIndexChanged += cboSelectCustomer_SelectedIndexChanged;
        }

        private void OrderForm_Load(object sender, EventArgs e)
        {
            loadCustomer();
            loadStore();
            loadStaff();

            isLoadingCustomers = true;
            rdbExitCustomer.Checked = true;
            isLoadingCustomers = false;

            ToggleCustomerInputs();
        }

        private void loadCustomer()
        {
            isLoadingCustomers = true;
            List<Customer> customers = CustomerService.GetAllCustomer();
            cboSelectCustomer.DataSource = null;
            cboSelectCustomer.DisplayMember = "FullName";
            cboSelectCustomer.ValueMember = "CustomerId";
            cboSelectCustomer.DataSource = customers;
            cboSelectCustomer.SelectedIndex = customers.Count > 0 ? 0 : -1;
            isLoadingCustomers = false;
        }

        private void loadStore()
        {
            isLoadingStores = true;
            cboStore.DisplayMember = "store_name";
            cboStore.ValueMember = "store_id";
            cboStore.DataSource = StoreService.GetAllStore();
            cboStore.SelectedIndex = -1;
            isLoadingStores = false;
        }

        private void loadStaff()
        {
            isLoadingStaff = true;
            StaffService staffService = new StaffService();
            List<Staff> staffs = staffService.GetAllStaff();
            cboOrderStaff.DataSource = null;
            cboOrderStaff.DisplayMember = "FullName";
            cboOrderStaff.ValueMember = "StaffId";
            cboOrderStaff.DataSource = staffs;
            cboOrderStaff.SelectedIndex = -1;
            isLoadingStaff = false;
        }

        private void CustomerMode_CheckedChanged(object sender, EventArgs e)
        {
            if (isLoadingCustomers) return;
            ToggleCustomerInputs();
        }

        private void ToggleCustomerInputs()
        {
            bool existing = rdbExitCustomer.Checked;
            cboSelectCustomer.Enabled = existing;

            txtFirstName.Enabled = !existing;
            txtLastName.Enabled = !existing;
            textPhone.Enabled = !existing;
            textEmail.Enabled = !existing;
            textCity.Enabled = !existing;

            if (existing)
            {
                FillCustomerFields();
            }
            else
            {
                txtFirstName.Clear();
                txtLastName.Clear();
                textPhone.Clear();
                textEmail.Clear();
                textCity.Clear();
                txtFirstName.Focus();
            }
        }

        private void cboSelectCustomer_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingCustomers) return;
            if (rdbExitCustomer.Checked)
            {
                FillCustomerFields();
            }
        }

        private void FillCustomerFields()
        {
            if (cboSelectCustomer.SelectedItem is Customer c)
            {
                txtFirstName.Text = c.FirstName;
                txtLastName.Text = c.LastName;
                textPhone.Text = c.Phone;
                textEmail.Text = c.Email;
                textCity.Text = c.City;
            }
        }

        private int GetSelectedOrNewCustomerId()
        {
            if (rdbExitCustomer.Checked)
            {
                if (cboSelectCustomer.SelectedValue == null)
                {
                    MessageBox.Show("Please select a customer.");
                    return 0;
                }
                return Convert.ToInt32(cboSelectCustomer.SelectedValue);
            }

            if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
            {
                MessageBox.Show("First name and last name are required.");
                return 0;
            }

            Customer newCustomer = new Customer
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Phone = textPhone.Text.Trim(),
                Email = textEmail.Text.Trim(),
                City = textCity.Text.Trim()
            };

            if (!CustomerService.Insert(newCustomer))
                return 0;

            loadCustomer();

            int createdId = 0;
            foreach (Customer c in CustomerService.GetAllCustomer())
            {
                if (c.CustomerId > createdId)
                    createdId = c.CustomerId;
            }
            return createdId;
        }

        private void groupBox2_Enter(object sender, EventArgs e) { }
        private void radioButton1_CheckedChanged(object sender, EventArgs e) { }

        private void cboStore_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (isLoadingStores || isLoadingStaff || cboStore.SelectedValue == null) return;

            if (cboStore.SelectedValue is int storeId)
            {
                selectedStoreId = storeId;
            }
            else if (!int.TryParse(cboStore.SelectedValue.ToString(), out selectedStoreId))
            {
                return;
            }

            selectedBrandId = 0;
            selectedCategoryId = 0;
            selectedProductId = 0;
            flpCategory.Controls.Clear();
            flpProduct.Controls.Clear();
            flpVehicle.Controls.Clear();

            LoadBrand(BrandService);
        }

        private void LoadBrand(BrandService brandService)
        {
            flpBrand.Controls.Clear();
            List<Brand> brands = brandService.GetBrandByStore(selectedStoreId);

            foreach (Brand brand in brands)
            {
                Button btnBrand = new Button
                {
                    Text = brand.brand_name,
                    Tag = brand,
                    Width = 100,
                    Height = 34,
                    Margin = new Padding(4)
                };
                btnBrand.Click += BrandButton_Click;
                flpBrand.Controls.Add(btnBrand);
            }
        }

        private void BrandButton_Click(object sender, EventArgs e)
        {
            if (sender is Button btn && btn.Tag is Brand brand)
            {
                selectedBrandId = brand.brand_id; // adjust property name if your Brand model uses BrandId
                selectedCategoryId = 0;
                selectedProductId = 0;
                flpProduct.Controls.Clear();
                flpVehicle.Controls.Clear();
                LoadCategory();
            }
        }
        

        private void LoadCategory()
        {
            flpCategory.Controls.Clear();
            // TODO: wire your CategoryService method once you share the screenshot/method name
        }

        private void LoadProduct()
        {
            flpProduct.Controls.Clear();
            // TODO: wire your ProductService method once you share the screenshot/method name
        }

        private void LoadVehicle()
        {
            flpVehicle.Controls.Clear();
            // TODO: wire your VehicleService method once you share the screenshot/method name
        }
    }
}