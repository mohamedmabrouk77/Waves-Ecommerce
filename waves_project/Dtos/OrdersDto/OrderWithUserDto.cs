using waves_project.Dtos.ItemOrderDto;

namespace waves_project.Dtos.OrdersDto
{
    public class OrderWithUserDto
    {
        public int OrderId { get; set; }
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }

        public string UserFullName { get; set; } = string.Empty;
        public string UserEmail { get; set; } = string.Empty;

        public List<OrderItemDto> Items { get; set; } = new();
    }
}
