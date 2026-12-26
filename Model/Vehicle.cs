namespace Car_sale.Forms.Model
{
    public class Vehicle
    {
        public int VehicleID { get; set; }
        public int ProductID { get; set; }
        public string ProductName { get; set; }
        public int SupplierID { get; set; }
        public int StoreID { get; set; }
        public string Vin { get; set; }
        public string EngineNumber { get; set; }
        public string Color { get; set; }
        public decimal PurchasePrice { get; set; }
        public string VehicleStatus { get; set; }
    }
}
