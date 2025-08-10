namespace waves_project.Models
{
    public class Product
    {
        public int Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public ICollection<ProductSize> Sizes { get; set; } = new List<ProductSize>();
        public List<string> Colors { get; set; } = new();
        public decimal Price { get; set; }
        public string Category { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public List<string> Images { get; set; }

        public string StatusProduct { get; set; } = string.Empty;
        public int SoldCount { get; set; } = 0;


        public ICollection<OrderItem> OrderItems { get; set; }
        public ICollection<ProductVariant> Variants { get; set; }

    }
}
