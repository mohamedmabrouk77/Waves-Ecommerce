using waves_project.Dtos;
using waves_project.Dtos.ProductsDto;
using waves_project.Models;

namespace waves_project.Services.ProductRepository
{
    public interface IProductRepository
    {
        public Task<IEnumerable<ProductCategoryDto>> GetAllAsync(string category = null);
        public Task<IEnumerable<ProductCategoryDto>> GetAllProductsAsync();
        public Task<GetProductDto?> GetByIdAsync(int id);
        public Task AddAsync(AddProductDto dto);
        public Task DeleteAsync(int id);
        public Task<IEnumerable<GetProductDto>> GetTopSellingProductsAsync(int count = 5);
        public Task<IEnumerable<GetProductDto>> GetLastFiveProductsAsync();
        public Task<bool> UpdateProductAsync(int productId, UpdateProductDto updateProductDto);
        
        public Task<int> GetTotalQuantityForProductAsync(int productId);
    }
}
