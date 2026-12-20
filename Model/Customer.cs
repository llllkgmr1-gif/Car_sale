namespace Car_sale.Forms.Model
{
    public class Customer
    {
        public int CustomerId { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public string Phone { get; set; }
        public string Email { get; set; }
        public string City { get; set; }

        public string FullName
        {
            get { return $"{CustomerId} - {FirstName} {LastName}".Trim(); }
        }
    }
}