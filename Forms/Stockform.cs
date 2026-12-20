using System;
using System.Windows.Forms;
using Car_sale.service;

namespace Car_sale
{
    public partial class Stockform : Form
    {
        private readonly StockService _stockService = new StockService();

        public Stockform()
        {
            InitializeComponent();
            textBox1.ReadOnly = true;
            this.Load += Stockform_Load;
            dgvStock.CellClick += dgvStock_CellClick;
            btnNew.Click += btnNew_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
        }

        private void Stockform_Load(object sender, EventArgs e)
        {
            LoadStocks();
        }

        private void LoadStocks()
        {
            try
            {
                dgvStock.DataSource = null;
                dgvStock.DataSource = _stockService.GetAllStock();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading stocks: " + ex.Message);
            }
        }

        private void dgvStock_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvStock.Rows[e.RowIndex];
            textBox1.Text = row.Cells["stock_id"].Value?.ToString() ?? "";
            textBox4.Text = row.Cells["store_id"].Value?.ToString() ?? "";
            textBox3.Text = row.Cells["quantity"].Value?.ToString() ?? "";
            textBox2.Text = row.Cells["product_id"].Value?.ToString() ?? "";
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            try
            {
                int storeId = int.Parse(textBox4.Text.Trim());
                int quantity = int.Parse(textBox3.Text.Trim());
                int productId = int.Parse(textBox2.Text.Trim());

                _stockService.Insert(storeId, quantity, productId);
                LoadStocks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error adding stock: " + ex.Message);
            }
        }

        private void btnUpdate_Click(object sender, EventArgs e)
        {
            try
            {
                int stockId = int.Parse(textBox1.Text.Trim());
                int storeId = int.Parse(textBox4.Text.Trim());
                int quantity = int.Parse(textBox3.Text.Trim());
                int productId = int.Parse(textBox2.Text.Trim());

                _stockService.Update(stockId, storeId, quantity, productId);
                LoadStocks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error updating stock: " + ex.Message);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            try
            {
                int stockId = int.Parse(textBox1.Text.Trim());

                if (MessageBox.Show("Delete stock " + stockId + "?", "Confirm",
                        MessageBoxButtons.YesNo, MessageBoxIcon.Warning) != DialogResult.Yes)
                    return;   // ចុច No → ឈប់ មិនលុប

                _stockService.Delete(stockId);
                LoadStocks();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error deleting stock: " + ex.Message);
            }
        }
    }
}