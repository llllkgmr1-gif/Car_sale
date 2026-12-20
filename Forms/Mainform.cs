using System;
using System.Windows.Forms;

namespace Car_sale.Forms
{
    public partial class Mainform : Form
    {
        public Mainform()
        {
            InitializeComponent();
        }

        private void Mainform_Load(object sender, EventArgs e)
        {
        }

        private void brandToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (BrandForm brandForm = new BrandForm())
            {
                brandForm.ShowDialog();
            }
        }

        private void categoryToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (CategoryForm categoryForm = new CategoryForm())
            {
                categoryForm.ShowDialog();
            }
        }

        private void productToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (Product productForm = new Product())
            {
                productForm.ShowDialog();
            }
        }

        private void supplierToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (SuppiersForm supplierForm = new SuppiersForm())
            {
                supplierForm.ShowDialog();
            }
        }

        private void vehicleToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (VehicleForm vehicleForm = new VehicleForm())
            {
                vehicleForm.ShowDialog();
            }
        }

        private void storeToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            using (Stockform stockForm = new Stockform())
            {
                stockForm.ShowDialog();
            }
        }

        private void orderToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (OrderForm orderForm = new OrderForm())
            {
                orderForm.ShowDialog();
            }
        }

        private void customerToolStripMenuItem_Click(object sender, EventArgs e)
        {
            using (CustomerForm customerForm = new CustomerForm())
            {
                customerForm.ShowDialog();
            }
        }
    }
}