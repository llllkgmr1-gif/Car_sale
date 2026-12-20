using Car_sale.service;
using System;
using System.Windows.Forms;

namespace Car_sale.Forms
{
    public partial class BrandForm : Form
    {
        private DataGridView dgvBrand;
        private Label lblBrandId;
        private TextBox brandId;
        private Label lblBrandName;
        private TextBox txtBrandName;
        private Button btnNew;
        private Button btnUpdate;
        private Button btnDelete;

        private readonly BrandService brandService = new BrandService();

        public BrandForm()
        {
            InitializeComponent();
        }

        private void BrandForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadBrand();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void LoadBrand()
        {
            dgvBrand.DataSource = brandService.GetAllBrand();
            ClearForm();
        }

        // សម្អាត textbox ទាំងពីរ និងលុបការជ្រើស row
        private void ClearForm()
        {
            brandId.Clear();
            txtBrandName.Clear();
            dgvBrand.ClearSelection();
            dgvBrand.CurrentCell = null;
            txtBrandName.Focus();
        }

        // អានលេខពី txtBrandId (ត្រូវជាលេខ ហើយធំជាង 0)
        private bool TryGetBrandId(out int id)
        {
            return int.TryParse(brandId.Text.Trim(), out id) && id > 0;
        }

        // រក row ក្នុង grid ដែលមាន id ត្រូវគ្នា (រកមិនឃើញ = null)
        private DataGridViewRow FindRow(int id)
        {
            foreach (DataGridViewRow row in dgvBrand.Rows)
            {
                if (Convert.ToInt32(row.Cells[0].Value) == id)
                    return row;
            }
            return null;
        }

        // ចុចលើ row ណាមួយ → ដាក់ id និង name ចូលប្រអប់
        private void dgvBrand_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ចុចលើ header

            DataGridViewRow row = dgvBrand.Rows[e.RowIndex];
            brandId.Text = Convert.ToString(row.Cells[0].Value);   // column ទី 1 = id
            txtBrandName.Text = Convert.ToString(row.Cells[1].Value); // column ទី 2 = name
        }

        // វាយ id ក្នុងប្រអប់ → រក row ត្រូវគ្នា ហើយបង្ហាញឈ្មោះ
        private void txtBrandId_TextChanged(object sender, EventArgs e)
        {
            int id;
            if (!TryGetBrandId(out id)) return;

            DataGridViewRow row = FindRow(id);
            if (row == null)
            {
                dgvBrand.ClearSelection();
                return;
            }

            row.Selected = true;
            txtBrandName.Text = Convert.ToString(row.Cells[1].Value);
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                // ID ជាលេខស្វ័យប្រវត្តិ ពី database
                if (brandId.Text.Trim() != "")
                {
                    MessageBox.Show("Brand ID is automatic. Click Clear before adding a new brand.");
                    return;
                }

                string brand_name = txtBrandName.Text.Trim();

                if (brand_name == "")
                {
                    MessageBox.Show("Please input brand name");
                    return;
                }

                brandService.Insert(brand_name);
                MessageBox.Show("Insert Success");
                LoadBrand();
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
                if (!TryGetBrandId(out id))
                {
                    MessageBox.Show("Please select a brand or input Brand ID to update.");
                    return;
                }

                if (FindRow(id) == null)
                {
                    MessageBox.Show("Brand ID " + id + " not found.");
                    return;
                }

                string brand_name = txtBrandName.Text.Trim();

                if (brand_name == "")
                {
                    MessageBox.Show("Please input brand name");
                    return;
                }

                brandService.Update(brand_name, id);
                MessageBox.Show("Update Success");
                LoadBrand();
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
                if (!TryGetBrandId(out id))
                {
                    MessageBox.Show("Please select a brand or input Brand ID to delete.");
                    return;
                }

                if (FindRow(id) == null)
                {
                    MessageBox.Show("Brand ID " + id + " not found.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this brand?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    brandService.Delete(id);
                    MessageBox.Show("Delete Success");
                    LoadBrand();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
        }

        private void InitializeComponent()
        {
            this.dgvBrand = new System.Windows.Forms.DataGridView();
            this.lblBrandId = new System.Windows.Forms.Label();
            this.brandId = new System.Windows.Forms.TextBox();
            this.lblBrandName = new System.Windows.Forms.Label();
            this.txtBrandName = new System.Windows.Forms.TextBox();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnUpdate = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBrand)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvBrand
            // 
            this.dgvBrand.AllowUserToAddRows = false;
            this.dgvBrand.AllowUserToDeleteRows = false;
            this.dgvBrand.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBrand.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBrand.Location = new System.Drawing.Point(30, 195);
            this.dgvBrand.MultiSelect = false;
            this.dgvBrand.Name = "dgvBrand";
            this.dgvBrand.ReadOnly = true;
            this.dgvBrand.RowHeadersWidth = 40;
            this.dgvBrand.RowTemplate.Height = 28;
            this.dgvBrand.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBrand.Size = new System.Drawing.Size(500, 200);
            this.dgvBrand.TabIndex = 8;
            this.dgvBrand.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvBrand_CellClick);
            // 
            // lblBrandId
            // 
            this.lblBrandId.AutoSize = true;
            this.lblBrandId.Location = new System.Drawing.Point(30, 33);
            this.lblBrandId.Name = "lblBrandId";
            this.lblBrandId.Size = new System.Drawing.Size(73, 20);
            this.lblBrandId.TabIndex = 0;
            this.lblBrandId.Text = "Brand ID";
            // 
            // brandId
            // 
            this.brandId.Location = new System.Drawing.Point(134, 30);
            this.brandId.Name = "brandId";
            this.brandId.Size = new System.Drawing.Size(120, 26);
            this.brandId.TabIndex = 1;
            this.brandId.TextChanged += new System.EventHandler(this.txtBrandId_TextChanged);
            // 
            // lblBrandName
            // 
            this.lblBrandName.AutoSize = true;
            this.lblBrandName.Location = new System.Drawing.Point(30, 78);
            this.lblBrandName.Name = "lblBrandName";
            this.lblBrandName.Size = new System.Drawing.Size(98, 20);
            this.lblBrandName.TabIndex = 2;
            this.lblBrandName.Text = "Brand Name";
            // 
            // txtBrandName
            // 
            this.txtBrandName.Location = new System.Drawing.Point(134, 75);
            this.txtBrandName.Name = "txtBrandName";
            this.txtBrandName.Size = new System.Drawing.Size(396, 26);
            this.txtBrandName.TabIndex = 3;
            // 
            // btnNew
            // 
            this.btnNew.Location = new System.Drawing.Point(51, 125);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(110, 41);
            this.btnNew.TabIndex = 4;
            this.btnNew.Text = "New";
            this.btnNew.UseVisualStyleBackColor = true;
            this.btnNew.Click += new System.EventHandler(this.btnNew_Click);
            // 
            // btnUpdate
            // 
            this.btnUpdate.Location = new System.Drawing.Point(216, 125);
            this.btnUpdate.Name = "btnUpdate";
            this.btnUpdate.Size = new System.Drawing.Size(110, 41);
            this.btnUpdate.TabIndex = 5;
            this.btnUpdate.Text = "Update";
            this.btnUpdate.UseVisualStyleBackColor = true;
            this.btnUpdate.Click += new System.EventHandler(this.btnUpdate_Click);
            // 
            // btnDelete
            // 
            this.btnDelete.Location = new System.Drawing.Point(390, 125);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(110, 41);
            this.btnDelete.TabIndex = 6;
            this.btnDelete.Text = "Delete";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);
            // 
            // BrandForm
            // 
            this.ClientSize = new System.Drawing.Size(560, 430);
            this.Controls.Add(this.dgvBrand);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.btnUpdate);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.txtBrandName);
            this.Controls.Add(this.lblBrandName);
            this.Controls.Add(this.brandId);
            this.Controls.Add(this.lblBrandId);
            this.Name = "BrandForm";
            this.Text = "Brand";
            this.Load += new System.EventHandler(this.BrandForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBrand)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
