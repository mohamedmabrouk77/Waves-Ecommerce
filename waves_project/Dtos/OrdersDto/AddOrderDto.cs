using waves_project.Dtos.ItemOrderDto;

namespace waves_project.Dtos.OrdersDto
{
    public class AddOrderDto
    {
        public string OrderName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public decimal Price { get; set; }
        public decimal TotalAmount { get; set; }
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;  // ➕ Add this
        public int UserId { get; set; }
        public string Status { get; set; } = "Pending"; // Default "Pending", allow override to "Callcancel"
        public List<OrderItemDto> Items { get; set; } = new();
    }
}
