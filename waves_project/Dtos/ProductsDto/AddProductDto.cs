using waves_project.Dtos.ItemOrderDto;
using waves_project.Models;

namespace waves_project.Dtos.ProductsDto
{
    public class AddProductDto
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public List<string> Sizes { get; set; } = new();
        public string Color { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public string Image1 { get; set; }
        public string Image2 { get; set; }
        public string Image3 { get; set; }
        public string StatusProduct { get; set; }

        public ICollection<OrderItemDto> OrderItemsDto { get; set; }

    }
}
