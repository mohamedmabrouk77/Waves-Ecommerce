using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using waves_project.AppDbContext;
using waves_project.Dtos;
using waves_project.Dtos.ItemOrderDto;
using waves_project.Dtos.ProductsDto;
using waves_project.Models;

namespace waves_project.Services.ProductRepository
{
    public class ProductRepository : IProductRepository
    {
        private readonly dbcontext _context;
        private readonly Cloudinary _cloudinary;

        public ProductRepository(dbcontext context, Cloudinary cloudinary)
        {
            _context = context;
            _cloudinary = cloudinary;
        }

        public async Task<IEnumerable<ProductCategoryDto>> GetAllProductsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Sizes)
                .Include(p => p.OrderItems)
                .ThenInclude(oi => oi.SelectedSizes)
                .Select(p => new ProductCategoryDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Sizes = p.Sizes.Select(s => s.Size).ToList(),
                    Colors = p.Colors,
                    Price = p.Price,
                    Category = p.Category,
                    Quantity = p.Quantity,
                    Images = p.Images,
                    StatusProduct = p.StatusProduct,
                })
                .ToListAsync();

            return products;
        }


        public async Task<IEnumerable<ProductCategoryDto>> GetAllAsync(string category = null)
        {
            var query = _context.Products
                .Include(p => p.Sizes)
                .Include(p => p.OrderItems)
                .ThenInclude(oi => oi.SelectedSizes)
                .Where(p => p.StatusProduct.ToLower() == "available")
                .AsQueryable();

            // مابينج يدعم كل الكلمات المحتملة لكل فئة
            var categoryKeywords = new Dictionary<string, List<string>>(StringComparer.OrdinalIgnoreCase)
    {
        { "أطفالي", new List<string> { "أطفالي", "اطفالي", "اطفال" } },
        { "حريمي", new List<string> { "حريمي", "نسائي", "سيدات" } },
        { "حج وعمره", new List<string> { "حج", "عمره", "حج وعمره" } },
        { "رجالي", new List<string> { "رجالي" } },
        { "عبايات", new List<string> { "عبايات", "عبايه", "عباية", "عبايه كاجوال" } }
    };

            if (!string.IsNullOrWhiteSpace(category))
            {
                category = category.Trim();

                if (categoryKeywords.ContainsKey(category))
                {
                    var keywords = categoryKeywords[category];

                    // البحث عن أي منتج يحتوي على أي كلمة من الكلمات المفتاحية
                    query = query.Where(p => keywords.Any(k => p.Category.ToLower().Contains(k.ToLower())));
                }
                else
                {
                    // لو الكاتيجوري مش معروف ➜ رجع ليست فاضية
                    return new List<ProductCategoryDto>();
                }
            }

            return await query
                .Select(p => new ProductCategoryDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Sizes = p.Sizes.Select(s => s.Size).ToList(),
                    Colors = p.Colors,
                    Price = p.Price,
                    Category = p.Category,
                    Quantity = p.Quantity,
                    Images = p.Images,
                    StatusProduct = p.StatusProduct,
                })
                .ToListAsync();
        }





        public async Task<GetProductDto?> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.OrderItems)
                .ThenInclude(oi => oi.SelectedSizes)
                .Include(p => p.Sizes)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return null;

            return new GetProductDto
            {
                Id = product.Id,
                Name = product.Name,
                Sizes = product.Sizes.Select(s => s.Size).ToList(),
                Colors = product.Colors,
                Price = product.Price,
                Category = product.Category,
                Quantity = product.Quantity,
                Images = product.Images,
                StatusProduct = product.StatusProduct,
                OrderItemsDto = product.OrderItems.Select(x => new OrderItemDto
                {
                    Price = x.Price,
                    ProductId = x.ProductId,
                    Quantity = x.Quantity,
                    SelectedColor = string.IsNullOrEmpty(x.SelectedColor)
                            ? new List<string>()
                            : x.SelectedColor.Split(",", StringSplitOptions.RemoveEmptyEntries).ToList(),
                    SelectedSizes = x.SelectedSizes.Select(s => s.Size).ToList()
                }).ToList()
            };
        }

        public async Task AddAsync(AddProductDto dto)
        {
            if (!decimal.TryParse(dto.Price.ToString(), out _))
                throw new ArgumentException("لا يمكن إدخال حروف في السعر.");

            if (!int.TryParse(dto.Quantity.ToString(), out _))
                throw new ArgumentException("لا يمكن إدخال حروف في الكمية.");

            if (dto.Price <= 0)
                throw new ArgumentException("السعر يجب أن يكون أكبر من صفر.");

            if (dto.Quantity < 0)
                throw new ArgumentException("الكمية لا يمكن أن تكون أقل من صفر.");

            if (dto.Category.Trim().ToLower() == "شنطة" && dto.Sizes != null && dto.Sizes.Any())
                throw new ArgumentException("لا يمكن اختيار مقاسات للشنط.");

            List<string> imageUrl = new List<string>();

            if (dto.Images != null)
            {
                foreach (var image in dto.Images)
                {
                    if (image != null)
                    {
                        using var stream = image.OpenReadStream();
                        var uploadParams = new ImageUploadParams
                        {
                            File = new FileDescription(image.FileName, stream),
                            Folder = "dotnet_upload"
                        };

                        var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                        if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                        {
                            imageUrl.Add(uploadResult.SecureUrl.ToString());
                        }
                    }
                }
            }

            var product = new Product
            {
                Name = dto.Name,
                Colors = dto.Colors,
                Price = dto.Price,
                Category = dto.Category,
                Quantity = dto.Quantity,
                StatusProduct = dto.Quantity > 0 ? "Available" : "Out of Stock",
                Sizes = dto.Sizes?.Select(size => new ProductSize { Size = size }).ToList(),
                Images = imageUrl
            };

            _context.Products.Add(product);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(int id)
        {
            var product = await _context.Products.FindAsync(id);
            if (product == null)
                throw new KeyNotFoundException("Product not found.");

            if (product.Images != null && product.Images.Any())
            {
                foreach (var item in product.Images)
                {
                    if (!string.IsNullOrEmpty(item))
                    {
                        var uri = new Uri(item);
                        string publicIdWithExtension = Path.GetFileName(uri.LocalPath);
                        string publicId = Path.GetFileNameWithoutExtension(publicIdWithExtension);

                        // استخدم نفس الفولدر اللي رفعت فيه الصور
                        string fullPublicId = $"dotnet_upload/{publicId}";

                        var deletionParams = new DeletionParams(fullPublicId);
                        await _cloudinary.DestroyAsync(deletionParams);
                    }
                }
            }

            _context.Products.Remove(product);
            await _context.SaveChangesAsync();
        }

        public async Task<IEnumerable<GetProductDto>> GetTopSellingProductsAsync(int count = 5)
        {
            var products = await _context.Products
                .Include(p => p.Sizes)
                .OrderByDescending(p => p.SoldCount)
                .Take(count)
                .Select(p => new GetProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Sizes = p.Sizes.Select(s => s.Size).ToList(),
                    Colors = p.Colors,
                    Price = p.Price,
                    Category = p.Category,
                    Quantity = p.Quantity,
                    Images = p.Images,
                    StatusProduct = p.StatusProduct,
                    SoldCount = p.SoldCount
                })
                .ToListAsync();

            return products;
        }

        public async Task<IEnumerable<GetProductDto>> GetLastFiveProductsAsync()
        {
            var products = await _context.Products
                .Include(p => p.Sizes)
                .OrderByDescending(p => p.Id) // Get latest by Id
                .Take(5)
                .Select(p => new GetProductDto
                {
                    Id = p.Id,
                    Name = p.Name,
                    Sizes = p.Sizes.Select(s => s.Size).ToList(),
                    Colors = p.Colors,
                    Price = p.Price,
                    Category = p.Category,
                    Quantity = p.Quantity,
                    Images = p.Images,
                    StatusProduct = p.StatusProduct,
                    SoldCount = p.SoldCount
                })
                .ToListAsync();

            return products;
        }



        public async Task<bool> UpdateProductAsync(int productId, UpdateProductDto updateProductDto)
        {
            var product = await _context.Products.Include(p => p.Sizes).FirstOrDefaultAsync(p => p.Id == productId);
            if (product == null)
                return false;

            // Validation
            if (string.IsNullOrWhiteSpace(updateProductDto.Name) || updateProductDto.Price <= 0 || updateProductDto.Quantity < 0)
                return false;

            product.Name = updateProductDto.Name;
            product.Price = updateProductDto.Price;
            product.Category = updateProductDto.Category;
            product.Quantity = updateProductDto.Quantity;
            product.StatusProduct = updateProductDto.StatusProduct;

            // Update Sizes
            product.Sizes.Clear();
            foreach (var size in updateProductDto.Sizes)
            {
                product.Sizes.Add(new ProductSize { Size = size, ProductId = productId });
            }

            // Update Colors (just list of strings)
            product.Colors.Clear();
            foreach (var color in updateProductDto.Colors)
            {
                product.Colors.Add(color);
            }

            // Upload New Images (just list of strings)
            if (updateProductDto.Images != null && updateProductDto.Images.Count > 0)
            {
                product.Images.Clear();

                foreach (var image in updateProductDto.Images)
                {
                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(image.FileName, image.OpenReadStream())
                    };
                    var uploadResult = await _cloudinary.UploadAsync(uploadParams);

                    product.Images.Add(uploadResult.SecureUrl.ToString());
                }
            }

            await _context.SaveChangesAsync();
            return true;
        }

    }
}
