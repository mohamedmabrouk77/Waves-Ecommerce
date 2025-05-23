using Microsoft.EntityFrameworkCore;
using waves_project.AppDbContext;
using waves_project.Dtos.ItemOrderDto;
using waves_project.Dtos.ProductsDto;
using waves_project.Models;

namespace waves_project.Services.ProductRepository
{
    public class ProductRepository : IProductRepository
    {
        private readonly dbcontext _context;

        public ProductRepository(dbcontext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<AddProductDto>> GetAllAsync()
        {
            return await _context.Products
                .Include(p => p.Sizes)
                .Include(p => p.OrderItems)
                .ThenInclude(oi => oi.SelectedSizes)
                .Select(p => new AddProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Sizes = p.Sizes.Select(s => s.Size).ToList(),
                    Color = p.Color,
                    Price = p.Price,
                    Category = p.Category,
                    Quantity = p.Quantity,
                    Image1 = p.Image1,
                    Image2 = p.Image2,
                    Image3 = p.Image3,
                    StatusProduct = p.StatusProduct,

                    OrderItemsDto = p.OrderItems.Select(x => new OrderItemDto
                    {
                        Price = x.Price,
                        ProductId = x.ProductId,
                        Quantity = x.Quantity,
                        SelectedColor = x.SelectedColor,
                        SelectedSizes = x.SelectedSizes.Select(s => s.Size).ToList()
                    }).ToList()
                })
                .ToListAsync();
        }


        public async Task<AddProductDto?> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.OrderItems)
                .ThenInclude(oi => oi.SelectedSizes)
                .Include(p => p.Sizes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return null;

            return new AddProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Sizes = product.Sizes.Select(s => s.Size).ToList(),
                Color = product.Color,
                Price = product.Price,
                Category = product.Category,
                Quantity = product.Quantity,
                Image1 = product.Image1,
                Image2 = product.Image2,
                Image3 = product.Image3,
                StatusProduct = product.StatusProduct,

                OrderItemsDto = product.OrderItems.Select(x => new OrderItemDto
                {
                    Price = x.Price,
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                    SelectedColor = x.SelectedColor,
                    SelectedSizes = x.SelectedSizes.Select(s => s.Size).ToList() 
                }).ToList()
            };
        }


        public async Task AddAsync(ProductDto dto)
        {
            if (dto.Price <= 0)
                throw new ArgumentException("Price must be zero or greater.");

            if(dto.Quantity == 0)
                throw new ArgumentException("Quantity must be zero or greater.");


            var product = new Product
            {
                Name = dto.Name,
                Color = dto.Color,
                Price = dto.Price,
                Category = dto.Category,
                Quantity = dto.Quantity,
                Image1 = dto.Image1,
                Image2 = dto.Image2,
                Image3 = dto.Image3,
                StatusProduct = dto.Quantity > 0 ? "Available" : "Out of Stock",
                Sizes = dto.Sizes.Select(size => new ProductSize { Size = size }).ToList()
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(int id, ProductDto dto)
        {
            var product = await _context.Products
                .Include(p => p.Sizes)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            if (dto.Price <= 0)
                throw new ArgumentException("Price must be zero or greater.");

            if (dto.Quantity == 0)
                throw new ArgumentException("Quantity must be zero or greater.");

            product.Name = dto.Name;
            product.Color = dto.Color;
            product.Price = dto.Price;
            product.Category = dto.Category;
            product.Quantity = dto.Quantity;
            product.Image1 = dto.Image1;
            product.Image2 = dto.Image2;
            product.Image3 = dto.Image3;
            product.StatusProduct = dto.Quantity > 0 ? "Available" : "Out of Stock";

            _context.ProductSizes.RemoveRange(product.Sizes);

            product.Sizes = dto.Sizes.Select(s => new ProductSize
            {
                Size = s,
            }).ToList();

            await _context.SaveChangesAsync();

        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }
    }
}
