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
        private readonly OrderCatalogService catalog = new OrderCatalogService();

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
            rdbExitCustomer.CheckedChanged += CustomerMode_CheckedChanged;
            rdbNewCustomer.CheckedChanged += CustomerMode_CheckedChanged;
            cboSelectCustomer.SelectedIndexChanged += cboSelectCustomer_SelectedIndexChanged;
            ConfigureCart();
            AutoScroll = true;
            AutoScrollMinSize = new Size(1304, 862);
            btnRemove.Click += RemoveCartRow;
            btnClearAll.Click += ClearCart;
            btnSaveOrder.Click += SaveOrder_Click;
            cboOrderStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            cboOrderStatus.SelectedIndex = 0;
            nudDiscount.ValueChanged += (sender, e) => UpdateCartTotals();
        }

        private void ConfigureCart()
        {
            dgvCat.ReadOnly = true;
            dgvCat.MultiSelect = false;
            dgvCat.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvCat.Columns.Clear();
            foreach (string name in new[] { "Product", "VIN", "Engine Number", "Color", "Purchase Price", "VehicleId" })
                dgvCat.Columns.Add(name, name);
            dgvCat.Columns["VehicleId"].Visible = false;
            foreach (FlowLayoutPanel panel in new[] { flpBrand, flpCategory, flpProduct, flpVehicle })
                panel.AutoScroll = true;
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
            if (isLoadingStores || isLoadingStaff) return;
            selectedStoreId = 0;
            selectedBrandId = 0;
            selectedCategoryId = 0;
            selectedProductId = 0;
            flpBrand.Controls.Clear();
            flpCategory.Controls.Clear();
            flpProduct.Controls.Clear();
            flpVehicle.Controls.Clear();
            if (cboStore.SelectedIndex < 0 || cboStore.SelectedValue == null ||
                !int.TryParse(cboStore.SelectedValue.ToString(), out selectedStoreId)) return;
            RunCatalog(() =>
            {
                foreach (Brand brand in catalog.GetBrands(selectedStoreId))
                    AddChoice(flpBrand, brand.brand_name, brand.brand_id, BrandButton_Click);
            });
        }

        private void RunCatalog(Action action)
        {
            try { action(); }
            catch (SqlException ex) { MessageBox.Show(ex.Message); }
        }

        private static void AddChoice(FlowLayoutPanel panel, string text, int id, EventHandler click)
        {
            Button button = new Button { Text = text, Tag = id, Width = 100, Height = 34 };
            button.Click += click;
            panel.Controls.Add(button);
        }

        private void BrandButton_Click(object sender, EventArgs e)
        {
            selectedBrandId = (int)((Button)sender).Tag;
            selectedCategoryId = selectedProductId = 0;
            flpCategory.Controls.Clear();
            flpProduct.Controls.Clear();
            flpVehicle.Controls.Clear();
            RunCatalog(() =>
            {
                foreach (Car_sale.Model.Category category in catalog.GetCategories(selectedStoreId, selectedBrandId))
                    AddChoice(flpCategory, category.CategoryName, category.CategoryId, CategoryButton_Click);
            });
        }

        private void CategoryButton_Click(object sender, EventArgs e)
        {
            selectedCategoryId = (int)((Button)sender).Tag;
            selectedProductId = 0;
            flpProduct.Controls.Clear();
            flpVehicle.Controls.Clear();
            RunCatalog(() =>
            {
                foreach (Car_sale.Forms.Model.Product product in catalog.GetProducts(selectedStoreId, selectedBrandId, selectedCategoryId))
                    AddChoice(flpProduct, product.ProductName, product.ProductID, ProductButton_Click);
            });
        }

        private void ProductButton_Click(object sender, EventArgs e)
        {
            selectedProductId = (int)((Button)sender).Tag;
            flpVehicle.Controls.Clear();
            RunCatalog(() =>
            {
                List<Vehicle> vehicles = catalog.GetVehicles(selectedStoreId, selectedProductId);
                if (vehicles.Count == 0)
                {
                    flpVehicle.Controls.Add(new Label
                    {
                        AutoSize = true,
                        Text = "No available vehicles for this store and product. Check the vehicle's store and status."
                    });
                    return;
                }
                foreach (Vehicle vehicle in vehicles)
                {
                    Button button = new Button
                    {
                        Text = "Product: " + vehicle.ProductName + "\nVIN: " + vehicle.Vin +
                            "\nEngine: " + vehicle.EngineNumber + "\nColor: " + vehicle.Color +
                            "\nPurchase Price: " + vehicle.PurchasePrice,
                        Tag = vehicle, Width = 190, Height = 150
                    };
                    button.Click += VehicleButton_Click;
                    flpVehicle.Controls.Add(button);
                }
            });
        }

        private void VehicleButton_Click(object sender, EventArgs e)
        {
            Vehicle vehicle = (Vehicle)((Button)sender).Tag;
            foreach (DataGridViewRow row in dgvCat.Rows)
            {
                if (!row.IsNewRow && Convert.ToInt32(row.Cells["VehicleId"].Value) == vehicle.VehicleID)
                {
                    MessageBox.Show("This vehicle is already in the cart.");
                    return;
                }
            }
            dgvCat.Rows.Add(vehicle.ProductName, vehicle.Vin, vehicle.EngineNumber,
                vehicle.Color, vehicle.PurchasePrice, vehicle.VehicleID);
            dgvCat.ClearSelection();
            UpdateCartTotals();
        }

        private void RemoveCartRow(object sender, EventArgs e)
        {
            if (dgvCat.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a row.");
                return;
            }
            dgvCat.Rows.RemoveAt(dgvCat.SelectedRows[0].Index);
            dgvCat.ClearSelection();
            UpdateCartTotals();
        }

        private void ClearCart(object sender, EventArgs e)
        {
            if (dgvCat.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }
            dgvCat.Rows.Clear();
            UpdateCartTotals();
        }

        private void UpdateCartTotals()
        {
            decimal subtotal = 0;
            foreach (DataGridViewRow row in dgvCat.Rows)
                if (!row.IsNewRow && row.Cells["Purchase Price"].Value != null)
                    subtotal += Convert.ToDecimal(row.Cells["Purchase Price"].Value);
            label18.Text = subtotal.ToString("N2");
            label19.Text = (subtotal * (1 - nudDiscount.Value / 100)).ToString("N2");
        }

        private void SaveOrder_Click(object sender, EventArgs e)
        {
            if (cboStore.SelectedIndex < 0 || cboStore.SelectedValue == null ||
                cboOrderStaff.SelectedIndex < 0 || cboOrderStaff.SelectedValue == null ||
                cboOrderStatus.SelectedItem == null)
            {
                MessageBox.Show("Select a store, staff member and order status.");
                return;
            }
            if (dgvCat.Rows.Count == 0)
            {
                MessageBox.Show("Cart is empty.");
                return;
            }

            Customer customer = null;
            int customerId = 0;
            if (rdbNewCustomer.Checked)
            {
                if (string.IsNullOrWhiteSpace(txtFirstName.Text) || string.IsNullOrWhiteSpace(txtLastName.Text))
                {
                    MessageBox.Show("Enter the customer's first and last name.");
                    return;
                }
                customer = new Customer
                {
                    FirstName = txtFirstName.Text.Trim(), LastName = txtLastName.Text.Trim(),
                    Phone = textPhone.Text.Trim(), Email = textEmail.Text.Trim(), City = textCity.Text.Trim()
                };
            }
            else
            {
                if (cboSelectCustomer.SelectedIndex < 0 || cboSelectCustomer.SelectedValue == null)
                {
                    MessageBox.Show("Select a customer.");
                    return;
                }
                customerId = Convert.ToInt32(cboSelectCustomer.SelectedValue);
            }

            try
            {
                var order = new Car_sale.Forms.Model.Order
                {
                    CustomerId = customerId, StoreId = Convert.ToInt32(cboStore.SelectedValue),
                    StaffId = Convert.ToInt32(cboOrderStaff.SelectedValue),
                    OrderStatus = cboOrderStatus.SelectedItem.ToString(), OrderDate = dtpOrderDate.Value.Date
                };
                var items = new List<OrderItem>();
                foreach (DataGridViewRow row in dgvCat.Rows)
                {
                    items.Add(new OrderItem
                    {
                        VehicleId = Convert.ToInt32(row.Cells["VehicleId"].Value),
                        ListPrice = Convert.ToDecimal(row.Cells["Purchase Price"].Value),
                        quantity = 1, discount = nudDiscount.Value
                    });
                }
                int orderId = OrderService.SaveOrder(order, customer, items);
                MessageBox.Show("Save Order Success: " + orderId, "Confirm Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                dgvCat.Rows.Clear();
                flpVehicle.Controls.Clear();
                UpdateCartTotals();
                if (customer != null) loadCustomer();
                rdbExitCustomer.Checked = true;
                cboStore.SelectedIndex = -1;
                cboOrderStaff.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Could not save order: " + ex.Message);
            }
        }
    }
}
