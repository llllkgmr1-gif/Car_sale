using Car_sale.service;
using System;
using System.Windows.Forms;

namespace Car_sale.Forms
{
    public partial class CategoryForm : Form
    {
        private readonly CategoryService categoryService = new CategoryService();

        public CategoryForm()
        {
            InitializeComponent();

            // ភ្ជាប់ event (Designer មិនបានភ្ជាប់ឱ្យ)
            this.Load += CategoryForm_Load;
            categoryId.TextChanged += txtCategoryID_TextChanged;
            dgvCategory.CellClick += dgvCategory_CellClick;
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void CategoryForm_Load(object sender, EventArgs e)
        {
            try
            {
                LoadCategory();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading categories: " + ex.Message);
            }
        }

        private void LoadCategory()
        {
            dgvCategory.DataSource = categoryService.GetAllCategory();
            
        }

        // សម្អាត textbox ទាំងពីរ និងលុបការជ្រើស row
       

        // អានលេខពី txtCategoryID (ត្រូវជាលេខ ហើយធំជាង 0)
        private bool TryGetCategoryId(out int id)
        {
            return int.TryParse(categoryId.Text.Trim(), out id) && id > 0;
        }

        // រក row ក្នុង grid ដែលមាន id ត្រូវគ្នា (រកមិនឃើញ = null)
        private DataGridViewRow FindRow(int id)
        {
            foreach (DataGridViewRow row in dgvCategory.Rows)
            {
                if (Convert.ToInt32(row.Cells[0].Value) == id)
                    return row;
            }
            return null;
        }

        // ចុចលើ row ណាមួយ → ដាក់ id និង name ចូលប្រអប់
        private void dgvCategory_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return; // ចុចលើ header

            DataGridViewRow row = dgvCategory.Rows[e.RowIndex];
            categoryId.Text = Convert.ToString(row.Cells[0].Value);   // column ទី 1 = id
            txtCategoryName.Text = Convert.ToString(row.Cells[1].Value); // column ទី 2 = name
        }

        // វាយ id ក្នុងប្រអប់ → រក row ត្រូវគ្នា ហើយបង្ហាញឈ្មោះ
        private void txtCategoryID_TextChanged(object sender, EventArgs e)
        {
            int id;
            if (!TryGetCategoryId(out id)) return;

            DataGridViewRow row = FindRow(id);
            if (row == null)
            {
                dgvCategory.ClearSelection();
                return;
            }

            row.Selected = true;
            txtCategoryName.Text = Convert.ToString(row.Cells[1].Value);
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            try
            {
                // ID ជាលេខស្វ័យប្រវត្តិ ពី database
                if (categoryId.Text.Trim() != "")
                {
                    MessageBox.Show("Category ID is automatic. Please erase the Category ID box before adding a new category.");
                    return;
                }

                string category_name = txtCategoryName.Text.Trim();

                if (category_name == "")
                {
                    MessageBox.Show("Please input category name");
                    return;
                }

                categoryService.Insert(category_name);
                MessageBox.Show("Insert Success");
                LoadCategory();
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
                if (!TryGetCategoryId(out id))
                {
                    MessageBox.Show("Please select a category or input Category ID to update.");
                    return;
                }

                if (FindRow(id) == null)
                {
                    MessageBox.Show("Category ID " + id + " not found.");
                    return;
                }

                string category_name = txtCategoryName.Text.Trim();

                if (category_name == "")
                {
                    MessageBox.Show("Please input category name");
                    return;
                }

                categoryService.Update(category_name, id);
                MessageBox.Show("Update Success");
                LoadCategory();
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
                if (!TryGetCategoryId(out id))
                {
                    MessageBox.Show("Please select a category or input Category ID to delete.");
                    return;
                }

                if (FindRow(id) == null)
                {
                    MessageBox.Show("Category ID " + id + " not found.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this category?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    categoryService.Delete(id);
                    MessageBox.Show("Delete Success");
                    LoadCategory();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
