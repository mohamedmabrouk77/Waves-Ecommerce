namespace waves_project.Dtos.OrdersDto
{
    public class OrderItemDetailsDto
    {
        public int ProductId { get; set; }
        public double Price { get; set; }
        public int Quantity { get; set; }
        public List<string> SelectedSizes { get; set; } = new();
        public List<string> SelectedColor { get; set; } = new();
    }
}
