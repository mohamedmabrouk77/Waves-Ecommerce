using waves_project.Dtos.ItemOrderDto;

namespace waves_project.Dtos.OrdersDto
{
    public class AddOrderDto
    {
        public string OrderName { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; } = DateTime.UtcNow;
        public double Price { get; set; }
        public double TotalAmount { get; set; }
        public string Address { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";
        public List<CreateOrderItemDto> Items { get; set; } = new();
    }
}