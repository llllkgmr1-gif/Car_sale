using System;
using System.Data;
using System.Windows.Forms;
using Car_sale.Forms.Model;
using Car_sale.service;

namespace Car_sale.Forms
{
    public partial class VehicleForm : Form
    {
        private readonly VehicleService _vehicleService = new VehicleService();

        public VehicleForm()
        {
            InitializeComponent();

            txtStatus.DropDownStyle = ComboBoxStyle.DropDownList;
            txtStatus.Items.AddRange(new object[] { "Available", "Unavailable" });
            txtStatus.SelectedIndex = 0;
            txtVehicleId.ReadOnly = true;
            numPurchasePrice.Maximum = 100000000m;
            numPurchasePrice.DecimalPlaces = 2;

            this.Load += VehicleForm_Load;
        }

        private void VehicleForm_Load(object sender, EventArgs e)
        {
            LoadForeignKeyCombos();
            LoadVehicles();
            ClearForm();
        }

        private void LoadForeignKeyCombos()
        {
            DataTable dtProducts = _vehicleService.GetProductsLookup();
            cboProduct.DataSource = dtProducts;
            cboProduct.DisplayMember = "display_text";
            cboProduct.ValueMember = "product_id";

            DataTable dtSuppliers = _vehicleService.GetSuppliersLookup();
            cboSupplier.DataSource = dtSuppliers;
            cboSupplier.DisplayMember = "display_text";
            cboSupplier.ValueMember = "supplier_id";

            DataTable dtStores = _vehicleService.GetStoresLookup();
            cboStore.DataSource = dtStores;
            cboStore.DisplayMember = "display_text";
            cboStore.ValueMember = "store_id";
        }

        private void LoadVehicles()
        {
            try
            {
                dgvVehicle.DataSource = null;
                dgvVehicle.DataSource = _vehicleService.GetAllVehicles();
                dgvVehicle.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dgvVehicle.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading vehicles: " + ex.Message);
            }
        }

        private void ClearForm()
        {
            txtVehicleId.Clear();
            txtVin.Clear();
            txtEngineNumber.Clear();
            txtColor.Clear();
            txtStatus.SelectedIndex = 0;
            numPurchasePrice.Value = 0;

            if (cboProduct.Items.Count > 0) cboProduct.SelectedIndex = 0;
            if (cboSupplier.Items.Count > 0) cboSupplier.SelectedIndex = 0;
            if (cboStore.Items.Count > 0) cboStore.SelectedIndex = 0;

            dgvVehicle.ClearSelection();
        }

        private Vehicle ReadFormData(bool includeId)
        {
            if (txtStatus.SelectedItem == null)
                throw new InvalidOperationException("Please select a vehicle status.");

            Vehicle v = new Vehicle
            {
                ProductID = Convert.ToInt32(cboProduct.SelectedValue),
                SupplierID = Convert.ToInt32(cboSupplier.SelectedValue),
                StoreID = Convert.ToInt32(cboStore.SelectedValue),
                Vin = txtVin.Text.Trim(),
                EngineNumber = txtEngineNumber.Text.Trim(),
                Color = txtColor.Text.Trim(),
                PurchasePrice = numPurchasePrice.Value,
                VehicleStatus = txtStatus.Text.Trim()
            };

            if (includeId)
            {
                v.VehicleID = int.Parse(txtVehicleId.Text.Trim());
            }

            return v;
        }

        private void dgvVehicle_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvVehicle.Rows[e.RowIndex];
            txtVehicleId.Text = row.Cells["vehicle_id"].Value?.ToString() ?? "";
            txtVin.Text = row.Cells["vin"].Value?.ToString() ?? "";
            txtEngineNumber.Text = row.Cells["engine_number"].Value?.ToString() ?? "";
            txtColor.Text = row.Cells["color"].Value?.ToString() ?? "";
            string status = row.Cells["vehicle_status"].Value?.ToString()?.Trim();
            txtStatus.SelectedIndex = string.Equals(status, "Available", StringComparison.OrdinalIgnoreCase) ? 0 :
                string.Equals(status, "Unavailable", StringComparison.OrdinalIgnoreCase) ? 1 : -1;

            if (row.Cells["purchase_price"].Value != null && row.Cells["purchase_price"].Value != DBNull.Value)
            {
                decimal price = Convert.ToDecimal(row.Cells["purchase_price"].Value);
                numPurchasePrice.Value = Math.Min(Math.Max(price, numPurchasePrice.Minimum), numPurchasePrice.Maximum);
            }

            if (row.Cells["product_id"].Value != null && row.Cells["product_id"].Value != DBNull.Value)
                cboProduct.SelectedValue = Convert.ToInt32(row.Cells["product_id"].Value);

            if (row.Cells["supplier_id"].Value != null && row.Cells["supplier_id"].Value != DBNull.Value)
                cboSupplier.SelectedValue = Convert.ToInt32(row.Cells["supplier_id"].Value);

            if (row.Cells["store_id"].Value != null && row.Cells["store_id"].Value != DBNull.Value)
                cboStore.SelectedValue = Convert.ToInt32(row.Cells["store_id"].Value);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVin.Text) || string.IsNullOrWhiteSpace(txtEngineNumber.Text))
                {
                    MessageBox.Show("Please enter VIN and Engine Number.");
                    return;
                }

                Vehicle v = ReadFormData(includeId: false);
                _vehicleService.Insert(v);

                MessageBox.Show("Vehicle added successfully.");
                LoadVehicles();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding vehicle: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVehicleId.Text))
                {
                    MessageBox.Show("Please select a vehicle row first.");
                    return;
                }

                Vehicle v = ReadFormData(includeId: true);
                _vehicleService.Update(v);

                MessageBox.Show("Vehicle updated successfully.");
                LoadVehicles();
                ClearForm();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating vehicle: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(txtVehicleId.Text))
                {
                    MessageBox.Show("Please select a vehicle row first.");
                    return;
                }

                int vehicleId = int.Parse(txtVehicleId.Text.Trim());
                DialogResult confirm = MessageBox.Show(
                    "Are you sure you want to delete this vehicle?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (confirm == DialogResult.Yes)
                {
                    _vehicleService.Delete(vehicleId);
                    MessageBox.Show("Vehicle deleted successfully.");
                    LoadVehicles();
                    ClearForm();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting vehicle: " + ex.Message);
            }
        }

        private void VehicleForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
