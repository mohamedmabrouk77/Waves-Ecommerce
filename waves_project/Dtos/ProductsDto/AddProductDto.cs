using waves_project.Dtos.ItemOrderDto;
using waves_project.Models;

namespace waves_project.Dtos.ProductsDto
{
    public class AddProductDto
    {
        public string Name { get; set; }
        public decimal Price { get; set; }
        public string Category { get; set; }
        public List<IFormFile>? Images { get; set; }
        public string VariantsJson { get; set; }
    }
}