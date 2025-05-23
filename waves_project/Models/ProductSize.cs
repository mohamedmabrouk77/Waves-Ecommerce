namespace waves_project.Models
{
    public class ProductSize
    {
        public int Id { get; set; }
        public string Size { get; set; } = string.Empty;

        public int ProductId { get; set; }
        public Product Product { get; set; }
    }
}
