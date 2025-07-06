namespace waves_project.Dtos.ProductsDto
{
    public class UpdateProductDto
    {
        public string Name { get; set; }
        public List<string> Sizes { get; set; } = new();
        public List<string> Colors { get; set; } = new();
        public decimal Price { get; set; }
        public string Category { get; set; }
        public int Quantity { get; set; }
        public List<IFormFile> Images { get; set; } = new();
        public string StatusProduct { get; set; } = "Available";
    }
}
