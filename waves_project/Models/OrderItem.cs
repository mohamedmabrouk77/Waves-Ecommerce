namespace waves_project.Models
{
    public class OrderItem
    {
        public int Id { get; set; }
        public int OrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }

        public ICollection<OrderItemSize> SelectedSizes { get; set; } = new List<OrderItemSize>();
        public string SelectedColor { get; set; } = string.Empty;

        public Order Order { get; set; }
        public Product Product { get; set; }
    }
}
