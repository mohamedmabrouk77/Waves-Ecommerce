namespace waves_project.Dtos.OrdersDto
{
    public class OrderItemDto
    {
        public int ProductId { get; set; }
        public double Price { get; set; }
        public List<string>? Images { get; set; }

        public List<ItemVariantDto> Variants { get; set; } = new();
    }
}