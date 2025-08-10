using CloudinaryDotNet;
using CloudinaryDotNet.Actions;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using waves_project.AppDbContext;
using waves_project.Dtos;
using waves_project.Dtos.ItemOrderDto;
using waves_project.Dtos.ProductsDto;
using waves_project.Models;
using System.Text.Json;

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

                    query = query.Where(p => keywords.Any(k => p.Category.ToLower().Contains(k.ToLower())));
                }
                else
                {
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
                if (string.IsNullOrWhiteSpace(dto.VariantsJson))
                    throw new ArgumentException("بيانات المتغيرات (Variants) مطلوبة.");

                List<ProductVariantDto> variants;
                try
                {
                    variants = JsonSerializer.Deserialize<List<ProductVariantDto>>(dto.VariantsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
                }
                catch (JsonException)
                {
                    throw new ArgumentException("تنسيق بيانات المتغيرات (Variants) غير صحيح. يجب أن يكون بصيغة JSON.");
                }

                if (variants == null || !variants.Any())
                    throw new ArgumentException("يجب إضافة متغير واحد على الأقل (يحتوي على اللون والكمية).");
                

                if (dto.Price <= 0)
                    throw new ArgumentException("السعر يجب أن يكون أكبر من صفر.");

                foreach (var variant in variants)
                {
                    if (variant.Quantity < 0)
                        throw new ArgumentException($"الكمية للمتغير (اللون: {variant.Color}, المقاس: {variant.Size}) لا يمكن أن تكون أقل من صفر.");
                }

                List<string> imageUrls = new List<string>();
                if (dto.Images != null)
                {
                    foreach (var image in dto.Images)
                    {
                        using var stream = image.OpenReadStream();
                        var uploadParams = new ImageUploadParams { File = new FileDescription(image.FileName, stream), Folder = "dotnet_upload" };
                        var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                        if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK) imageUrls.Add(uploadResult.SecureUrl.ToString());
                    }
                }

                int totalQuantity = variants.Sum(v => v.Quantity);
                var uniqueColors = variants.Select(v => v.Color).Distinct().ToList();
                var uniqueSizes = variants.Where(v => !string.IsNullOrWhiteSpace(v.Size)).Select(v => v.Size!).Distinct().ToList();

                var product = new Product
                {
                    Name = dto.Name,
                    Price = dto.Price,
                    Category = dto.Category,
                    Quantity = totalQuantity,
                    StatusProduct = totalQuantity > 0 ? "Available" : "Out of Stock",
                    Colors = uniqueColors,
                    Sizes = uniqueSizes.Select(size => new ProductSize { Size = size }).ToList(),
                    Images = imageUrls
                };

                _context.Products.Add(product);
                await _context.SaveChangesAsync();

                var productVariants = variants.Select(v => new ProductVariant
                {
                    ProductId = product.Id,
                    Color = v.Color,
                    Size = v.Size,
                    Quantity = v.Quantity
                }).ToList();

                _context.ProductVariants.AddRange(productVariants);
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
                .OrderByDescending(p => p.Id) 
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



        public async Task<bool> UpdateProductAsync(int productId, UpdateProductDto dto)
        {
            var product = await _context.Products
                .Include(p => p.Variants) 
                .Include(p => p.Sizes)    
                .FirstOrDefaultAsync(p => p.Id == productId);

            if (product == null)
            {
                return false; 
            }

            if (string.IsNullOrWhiteSpace(dto.VariantsJson))
                throw new ArgumentException("بيانات المتغيرات (Variants) مطلوبة للتحديث.");

            List<ProductVariantDto> variants;
            try
            {
                variants = JsonSerializer.Deserialize<List<ProductVariantDto>>(dto.VariantsJson, new JsonSerializerOptions { PropertyNameCaseInsensitive = true });
            }
            catch (JsonException)
            {
                throw new ArgumentException("تنسيق JSON لبيانات المتغيرات (Variants) غير صحيح.");
            }

            if (variants == null || !variants.Any() || variants.Any(v => v.Quantity < 0))
                throw new ArgumentException("يجب توفير متغير واحد على الأقل، ويجب أن تكون الكمية موجبة.");

            if (dto.Images != null && dto.Images.Any())
            {
                if (product.Images != null && product.Images.Any())
                {
                    foreach (var imageUrl in product.Images)
                    {
                        if (!string.IsNullOrEmpty(imageUrl))
                        {
                            var uri = new Uri(imageUrl);
                            string publicId = Path.GetFileNameWithoutExtension(uri.LocalPath);
                            string fullPublicId = $"dotnet_upload/{publicId}"; // تأكد من أن هذا هو اسم المجلد الصحيح
                            await _cloudinary.DestroyAsync(new DeletionParams(fullPublicId));
                        }
                    }
                }

                var newImageUrls = new List<string>();
                foreach (var imageFile in dto.Images)
                {
                    using var stream = imageFile.OpenReadStream();
                    var uploadParams = new ImageUploadParams
                    {
                        File = new FileDescription(imageFile.FileName, stream),
                        Folder = "dotnet_upload"
                    };
                    var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                    if (uploadResult.StatusCode == System.Net.HttpStatusCode.OK)
                    {
                        newImageUrls.Add(uploadResult.SecureUrl.ToString());
                    }
                }
                product.Images = newImageUrls;
            }

            if (product.Variants != null && product.Variants.Any())
            {
                _context.ProductVariants.RemoveRange(product.Variants);
            }

            var newVariants = variants.Select(v => new ProductVariant
            {
                ProductId = productId,
                Color = v.Color,
                Size = v.Size,
                Quantity = v.Quantity
            }).ToList();
            _context.ProductVariants.AddRange(newVariants);

            product.Name = dto.Name;
            product.Price = dto.Price;
            product.Category = dto.Category;

            product.Quantity = newVariants.Sum(v => v.Quantity);
            product.StatusProduct = product.Quantity > 0 ? "Available" : "Out of Stock";

            product.Colors = newVariants.Select(v => v.Color).Distinct().ToList();

            product.Sizes.Clear();
            var uniqueSizes = newVariants
                .Where(v => !string.IsNullOrWhiteSpace(v.Size))
                .Select(v => v.Size!)
                .Distinct();

            foreach (var size in uniqueSizes)
            {
                product.Sizes.Add(new ProductSize { ProductId = productId, Size = size });
            }

            await _context.SaveChangesAsync();

            return true;
        }



        public async Task<int> GetTotalQuantityForProductAsync(int productId)
        {
            return await _context.ProductVariants
                .Where(v => v.ProductId == productId)
                .SumAsync(v => v.Quantity);
        }

    }
}
