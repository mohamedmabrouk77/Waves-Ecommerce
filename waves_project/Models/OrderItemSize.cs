namespace waves_project.Models
{
    public class OrderItemSize
    {
        public int Id { get; set; }

        public int OrderItemId { get; set; }
        public OrderItem OrderItem { get; set; }

        public string Size { get; set; } = string.Empty;
    }
}
