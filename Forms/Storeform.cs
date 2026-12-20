using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;



using Car_sale.service;

namespace Car_sale.Forms
{
    public partial class StoresForm : Form
    {
        private readonly StoreService storeService = new StoreService();

        public StoresForm()
        {
            InitializeComponent();
            
              this.Load += new System.EventHandler(this.StoresForm_Load);
            this.Insert.Click += new System.EventHandler(this.btnNew_Click);
            this.Update.Click += new System.EventHandler(this.btnUpdate_Click);
            this.Delete.Click += new System.EventHandler(this.btnDelete_Click);
        }

        private void StoresForm_Load(object sender, EventArgs e)
        {
            try
            {
                dgvStore.DataSource = storeService.GetAllStore();
                LoadStores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadStores()
        {
            dgvStore.DataSource = storeService.GetAllStore();
            ClearForm();
        }

        // Clear all textboxes
        private void ClearForm()
        {
            txtID.Clear();
            txtName.Clear();
            txtPhone.Clear();
            txtCity.Clear();

            dgvStore.ClearSelection();
            dgvStore.CurrentCell = null;

            txtID.Focus();
        }

        // Check Store ID
        private bool TryGetStoreId(out int id)
        {
            return int.TryParse(txtID.Text.Trim(), out id) && id > 0;
        }

        // Find store by ID
        private DataGridViewRow FindRow(int id)
        {
            foreach (DataGridViewRow row in dgvStore.Rows)
            {
                if (Convert.ToInt32(row.Cells[0].Value) == id)
                    return row;
            }

            return null;
        }

        // Click row to display store information
        private void dgvStores_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            DataGridViewRow row = dgvStore.Rows[e.RowIndex];

            txtID.Text = Convert.ToString(row.Cells[0].Value);
            txtName.Text = Convert.ToString(row.Cells[1].Value);
            txtPhone.Text = Convert.ToString(row.Cells[2].Value);
            txtCity.Text = Convert.ToString(row.Cells[3].Value);
        }

        // New Store
        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                string storeName = txtName.Text.Trim();
                string phone = txtPhone.Text.Trim();
                string city = txtCity.Text.Trim();

                storeService.Insert(storeName, phone, city);
                LoadStores(); // or your grid refresh method
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding store: " + ex.Message);
            }
        }

        // Update Store
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!TryGetStoreId(out id))
                {
                    MessageBox.Show("Please select a store or input Store ID to update.");
                    return;
                }

                if (FindRow(id) == null)
                {
                    MessageBox.Show("Store ID " + id + " not found.");
                    return;
                }

                string name = txtName.Text.Trim();

                if (name == "")
                {
                    MessageBox.Show("Please input store name.");
                    return;
                }

                storeService.Update(
                    id,
                    name,
                    txtPhone.Text.Trim(),
                    txtCity.Text.Trim()
                );

                MessageBox.Show("Update Success");
                LoadStores();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        // Delete Store
        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int id;

                if (!TryGetStoreId(out id))
                {
                    MessageBox.Show("Please select a store or input Store ID to delete.");
                    return;
                }

                if (FindRow(id) == null)
                {
                    MessageBox.Show("Store ID " + id + " not found.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this store?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo
                );

                if (result == DialogResult.Yes)
                {
                    storeService.Delete(id);

                    MessageBox.Show("Delete Success");
                    LoadStores();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void txtID_Click(object sender, EventArgs e)
        {

        }

        private void dgvStore_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ចុចលើ header

            DataGridViewRow row = dgvStore.Rows[e.RowIndex];
            txtID.Text = Convert.ToString(row.Cells[0].Value);
            txtName.Text = Convert.ToString(row.Cells[1].Value);
            txtPhone.Text = Convert.ToString(row.Cells[2].Value);
            txtCity.Text = Convert.ToString(row.Cells[3].Value);
        }

        private void StoresForm_Load_1(object sender, EventArgs e)
        {

        }
    }
}
