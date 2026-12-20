using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Car_sale.Model
{
    public class OrderItem
    {
        public int OrderItemId { get; set; }
        public int OrderId { get; set; }
        public string VehicleName { get; set; }
        public int VehicleId { get; set; }
        public decimal ListPrice { get; set; }
        public int quantity { get; set; }

        public decimal discount { get; set; }
    }
}
