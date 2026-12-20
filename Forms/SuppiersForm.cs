using System;
using System.Windows.Forms;
using Car_sale.service;

namespace Car_sale.Forms
{
    public partial class SuppiersForm : Form
    {
        private readonly SupplierService supplierService = new SupplierService();

        public SuppiersForm()
        {
            InitializeComponent();
        }

        private void SuppiersForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadSuppliers()
        {
            dgvSuppliers.DataSource = supplierService.GetAllSupplier();
            ClearForm();
        }

        // សម្អាត textbox ទាំងអស់ និងលុបការជ្រើស row
        private void ClearForm()
        {
            txtSupplierID.Clear();
            txtSupplierName.Clear();
            txtPhone.Clear();
            txtEmail.Clear();
            txtCity.Clear();
            dgvSuppliers.ClearSelection();
            dgvSuppliers.CurrentCell = null;
            txtSupplierID.Focus();
        }

        // អានលេខពី txtSupplierID (ត្រូវជាលេខ ហើយធំជាង 0)
        private bool TryGetSupplierId(out int id)
        {
            return int.TryParse(txtSupplierID.Text.Trim(), out id) && id > 0;
        }

        // រក row ក្នុង grid ដែលមាន id ត្រូវគ្នា (រកមិនឃើញ = null)
        private DataGridViewRow FindRow(int id)
        {
            foreach (DataGridViewRow row in dgvSuppliers.Rows)
            {
                if (Convert.ToInt32(row.Cells[0].Value) == id)
                    return row;
            }
            return null;
        }

        // ចុចលើ row ណាមួយ → ដាក់ទិន្នន័យទាំង ៥ ចូលប្រអប់
        // លំដាប់ column: 0=id, 1=name, 2=phone, 3=email, 4=city
        private void dgvSuppliers_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ចុចលើ header

            DataGridViewRow row = dgvSuppliers.Rows[e.RowIndex];
            txtSupplierID.Text = Convert.ToString(row.Cells[0].Value);
            txtSupplierName.Text = Convert.ToString(row.Cells[1].Value);
            txtPhone.Text = Convert.ToString(row.Cells[2].Value);
            txtEmail.Text = Convert.ToString(row.Cells[3].Value);
            txtCity.Text = Convert.ToString(row.Cells[4].Value);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                int id;
                if (!TryGetSupplierId(out id))
                {
                    MessageBox.Show("Please input Supplier ID (a number greater than 0).");
                    return;
                }

                if (FindRow(id) != null)
                {
                    MessageBox.Show("Supplier ID " + id + " already exists.");
                    return;
                }

                string name = txtSupplierName.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please input supplier name");
                    return;
                }

                supplierService.Insert(id, name, txtPhone.Text.Trim(), txtEmail.Text.Trim(), txtCity.Text.Trim());
                MessageBox.Show("Insert Success");
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id;
                if (!TryGetSupplierId(out id))
                {
                    MessageBox.Show("Please select a supplier or input Supplier ID to update.");
                    return;
                }

                if (FindRow(id) == null)
                {
                    MessageBox.Show("Supplier ID " + id + " not found.");
                    return;
                }

                string name = txtSupplierName.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please input supplier name");
                    return;
                }

                supplierService.Update(id, name, txtPhone.Text.Trim(), txtEmail.Text.Trim(), txtCity.Text.Trim());
                MessageBox.Show("Update Success");
                LoadSuppliers();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id;
                if (!TryGetSupplierId(out id))
                {
                    MessageBox.Show("Please select a supplier or input Supplier ID to delete.");
                    return;
                }

                if (FindRow(id) == null)
                {
                    MessageBox.Show("Supplier ID " + id + " not found.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this supplier?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    supplierService.Delete(id);
                    MessageBox.Show("Delete Success");
                    LoadSuppliers();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
