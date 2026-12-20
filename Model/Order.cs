using System;

namespace Car_sale.Forms.Model
{
    public class Order
    {
        public int OrderId { get; set; }
        public int CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string OrderStatus { get; set; }
        public DateTime OrderDate { get; set; }
        public int StaffId { get; set; }
        public string StaffName { get; set; }
        public int StoreId { get; set; }
        public string StoreName { get; set; }
    }
}