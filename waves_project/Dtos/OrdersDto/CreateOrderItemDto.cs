namespace waves_project.Dtos.OrdersDto
{
    public class CreateOrderItemDto
    {
        public int ProductId { get; set; }
        public double Price { get; set; }
        public List<ItemVariantDto> Variants { get; set; } = new();
    }
}
