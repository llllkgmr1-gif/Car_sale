namespace Car_sale.Forms.Model
{
    public class Staff
    {
        public int StaffId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Email { get; set; }
        public string Phone { get; set; }
        public bool Active { get; set; }
        public int StoreId { get; set; }
        public int? ManagerId { get; set; }

        public string FullName
        {
            get { return $"{StaffId} - {FirstName} {LastName}".Trim(); }
        }
    }
}