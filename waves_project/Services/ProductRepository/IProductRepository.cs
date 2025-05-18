using waves_project.Dtos.ProductsDto;
using waves_project.Models;

namespace waves_project.Services.ProductRepository
{
    public interface IProductRepository
    {
        public Task<IEnumerable<AddProductDto>> GetAllAsync();
        public Task<AddProductDto?> GetByIdAsync(int id);
        public Task AddAsync(ProductDto dto);
        public Task UpdateAsync(int id,ProductDto dto);
        public Task DeleteAsync(int id);
    }
}
