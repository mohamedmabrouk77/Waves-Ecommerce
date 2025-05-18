namespace waves_project.Models
{
    public class Order
    {
        public int Id { get; set; }
        public string OrderName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal Price { get; set; }  // if different from TotalAmount
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = "Pending";
        public string PhoneNumber { get; set; } = string.Empty;  // ➕ Add this


        public int UserId { get; set; }
        public User User { get; set; }

        public string Address { get; set; } = string.Empty;

        public List<OrderItem> OrderItems { get; set; }
    }
}
