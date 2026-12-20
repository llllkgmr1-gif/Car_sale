using Car_sale.service;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Car_sale.Forms.Model;
namespace Car_sale.Forms
{

    public partial class Product : Form
    {
        ProductService productService = new ProductService();
        BrandService brandService = new BrandService();
        CategoryService categoryService = new CategoryService();

        // Product មិនមាន textbox ID ទេ ដូច្នេះចាំ ID របស់ row ដែលបានចុច ទុកក្នុងអថេរនេះ (ប្រើពេល Update/Delete)
        private int selectedProductID = 0;

        public Product()
        {
            InitializeComponent();
            dgvProduct.CellClick += dgvProduct_CellClick;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cboxCategory_SelectedIndexChanged(object sender, EventArgs e)
        {

        }
        private void Product_Load(object sender, EventArgs e)
        {
            LoadProducts();
            numupDown1.ResetText();
            numupDown2.ResetText();
            LoadBrand();
            LoadCategory();
        }
        private void LoadProducts()
        {
            dgvProduct.DataSource = productService.GetAll();
            dgvProduct.Columns["ProductId"].HeaderText = "ID";
            dgvProduct.Columns["ProductName"].HeaderText = "Product Name";
            dgvProduct.Columns["BrandName"].HeaderText = "Brand Name";
            dgvProduct.Columns["CategoryName"].HeaderText = "Category Name";
            dgvProduct.Columns["Model_year"].HeaderText = "Model";
            dgvProduct.Columns["List_price"].HeaderText = "List Price";

            dgvProduct.Columns["BrandID"].Visible = false;
            dgvProduct.Columns["CategoryID"].Visible = false;

            dgvProduct.ClearSelection();
            dgvProduct.CurrentCell = null;
            ClearForm();
        }
        private void LoadBrand()
        {
            cboxBrand.DataSource = brandService.GetAllBrand();
            cboxBrand.DisplayMember = "Brand_Name";
            cboxBrand.ValueMember = "brand_id";
        }
        private void LoadCategory()
        {
            cboxCategory.DataSource = categoryService.GetAllCategory();
            cboxCategory.DisplayMember = "category_name";
            cboxCategory.ValueMember = "category_id";
        }

        // សម្អាតឈ្មោះ និងភ្លេច row ដែលបានជ្រើស
        private void ClearForm()
        {
            selectedProductID = 0;
            productName.Clear();
        }

        // ចុចលើ row ណាមួយ → ដាក់ទិន្នន័យចូលប្រអប់ និងចាំ ID
        private void dgvProduct_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvProduct.Rows[e.RowIndex];
                selectedProductID = Convert.ToInt32(row.Cells["ProductId"].Value);
                productName.Text = row.Cells["ProductName"].Value.ToString();
                cboxBrand.SelectedValue = Convert.ToInt32(row.Cells["BrandID"].Value);
                cboxCategory.SelectedValue = Convert.ToInt32(row.Cells["CategoryID"].Value);
                numupDown1.Value = Convert.ToInt32(row.Cells["Model_year"].Value);
                numupDown2.Value = Convert.ToDecimal(row.Cells["List_price"].Value);
            }
        }

        private void btnAdd_Click(object sender, EventArgs e)//button add
        {
            string product_name = productName.Text.Trim();

            if (string.IsNullOrEmpty(product_name))
            {
                MessageBox.Show("Please input your product name.");
                return;
            }

            int brand_id = Convert.ToInt32(cboxBrand.SelectedValue);
            int category_id = Convert.ToInt32(cboxCategory.SelectedValue);
            int model_year = Convert.ToInt32(numupDown1.Value);
            decimal list_price = numupDown2.Value;

            try
            {
                // ឈ្មោះ property ត្រូវដូច Model/Product.cs បេះបិទ
                Model.Product p = new Model.Product();
                p.ProductName = product_name;
                p.BrandID = brand_id;
                p.CategoryID = category_id;
                p.Model_year = model_year;
                p.List_price = list_price;

                bool result = productService.insert(p);
                if (result)
                {
                    MessageBox.Show("insert product sucessfully");
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show("Insert product false");
                }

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
                if (selectedProductID <= 0)
                {
                    MessageBox.Show("Please select a product to update.");
                    return;
                }

                string product_name = productName.Text.Trim();

                if (product_name == "")
                {
                    MessageBox.Show("Please input product name");
                    return;
                }

                Model.Product p = new Model.Product();
                p.ProductID = selectedProductID;
                p.ProductName = product_name;
                p.BrandID = Convert.ToInt32(cboxBrand.SelectedValue);
                p.CategoryID = Convert.ToInt32(cboxCategory.SelectedValue);
                p.Model_year = Convert.ToInt32(numupDown1.Value);
                p.List_price = numupDown2.Value;

                if (productService.update(p))
                {
                    MessageBox.Show("Update Success");
                    LoadProducts();
                }
                else
                {
                    MessageBox.Show("Update failed. Product not found.");
                }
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
                if (selectedProductID <= 0)
                {
                    MessageBox.Show("Please select a product to delete.");
                    return;
                }

                DialogResult result = MessageBox.Show(
                    "Are you sure you want to delete this product?",
                    "Confirm Delete",
                    MessageBoxButtons.YesNo);

                if (result == DialogResult.Yes)
                {
                    if (productService.delete(new Car_sale.Forms.Model.Product { ProductID = selectedProductID }))
                    {
                        MessageBox.Show("Delete Success");
                        LoadProducts();
                    }
                    else
                    {
                        MessageBox.Show("Delete failed. Product not found.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
