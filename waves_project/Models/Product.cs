namespace waves_project.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<ProductSize> Sizes { get; set; } = new List<ProductSize>();
        public string Color { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }

        public string Image1 { get; set; } = string.Empty;
        public string Image2 { get; set; } = string.Empty;
        public string Image3 { get; set; } = string.Empty;

        public string StatusProduct { get; set; } = string.Empty;



        public ICollection<OrderItem> OrderItems { get; set; }
    }
}
