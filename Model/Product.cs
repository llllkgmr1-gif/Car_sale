using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_sale.Forms.Model
{
    public class Product
    {//for easier to add data to dgv
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int BrandID { get; set; }

        public string BrandName { get; set; }
        public int CategoryID { get; set; }
        public string CategoryName { get; set; }
        public int Model_year { get; set; }
        public decimal List_price { get; set; }
    }
}
