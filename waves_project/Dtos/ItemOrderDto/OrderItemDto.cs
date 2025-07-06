namespace waves_project.Dtos.ItemOrderDto
{
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; }
        public decimal Price { get; set; }
        public List<string> SelectedSizes { get; set; } = new();
        public List<string> SelectedColor { get; set; } = new();

        public List<string> Images { get; set; } = new();
    }
}
