using Microsoft.EntityFrameworkCore;
using waves_project.AppDbContext;
using waves_project.Dtos.ItemOrderDto;
using waves_project.Dtos.OrdersDto;
using waves_project.Models;

namespace waves_project.Services.OrderRepository
{
    public class OrderRepository : IOrderRepository
    {
        private readonly dbcontext _context;

        public OrderRepository(dbcontext context)
        {
            _context = context;
        }

        public async Task<Order> AddOrderAsync(AddOrderDto dto)
        {
            if (!decimal.TryParse(dto.Price.ToString(), out _))
                throw new ArgumentException("لا يمكن إضافة حروف في السعر.");
            if (!decimal.TryParse(dto.TotalAmount.ToString(), out _))
                throw new ArgumentException("لا يمكن إضافة حروف في إجمالي السعر.");
            foreach (var item in dto.Items)
            {
                if (!decimal.TryParse(item.Price.ToString(), out _))
                    throw new ArgumentException("لا يمكن إضافة حروف في سعر المنتج.");
            }

            var orderItems = dto.Items.SelectMany(item =>
                item.Variants.Select(variant => new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = variant.Quantity,
                    Price = (decimal)item.Price,
                    SelectedColor = variant.Color,
                    SelectedSizes = string.IsNullOrWhiteSpace(variant.Size)
                        ? new List<OrderItemSize>()
                        : new List<OrderItemSize> { new OrderItemSize { Size = variant.Size } }
                })
            ).ToList();

            var order = new Order
            {
                OrderName = dto.OrderName,
                OrderDate = dto.OrderDate,
                Price = (decimal)dto.Price,
                TotalAmount = (decimal)dto.TotalAmount,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber,
                Status = dto.Status,
                OrderItems = orderItems
            };

            _context.Orders.Add(order);

            if (dto.Status.Trim().ToLower() == "completed")
            {
                foreach (var item in dto.Items)
                {
                    foreach (var variant in item.Variants)
                    {
                        var dbVariant = await _context.ProductVariants
                            .FirstOrDefaultAsync(v =>
                                v.ProductId == item.ProductId &&
                                v.Color == variant.Color &&
                                (v.Size ?? string.Empty) == (variant.Size ?? string.Empty)
                            );

                        if (dbVariant == null)
                            throw new Exception($"❌ المتغير غير موجود: المنتج #{item.ProductId}, اللون: {variant.Color}, المقاس: {variant.Size ?? "N/A"}.");

                        if (dbVariant.Quantity < variant.Quantity)
                            throw new Exception($"❌ الكمية المطلوبة أكبر من المتوفرة: المنتج #{item.ProductId}, اللون: {variant.Color}, المقاس: {variant.Size ?? "N/A"}, المتاح: {dbVariant.Quantity}, المطلوب: {variant.Quantity}");

                        dbVariant.Quantity -= variant.Quantity;
                    }
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        int totalQtySoldInOrder = item.Variants.Sum(v => v.Quantity);
                        product.SoldCount += totalQtySoldInOrder;
                        var remainingTotalQty = await _context.ProductVariants
                            .Where(v => v.ProductId == item.ProductId)
                            .SumAsync(v => v.Quantity);
                        product.Quantity = remainingTotalQty;
                        product.StatusProduct = remainingTotalQty > 0 ? "Available" : "Out of Stock";
                    }
                }
            }

            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<GetOrder?> GetOrderByIdAsync(int id)
        {
            var order = await _context.Orders
                .AsNoTracking() 
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.SelectedSizes)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (order == null) return null;

            var orderItemsDto = order.OrderItems
                .GroupBy(oi => new { oi.ProductId, oi.Price, oi.Product.Images })
                .Select(g => new waves_project.Dtos.OrdersDto.OrderItemDto
                {
                    ProductId = g.Key.ProductId,
                    Price = (double)g.Key.Price,
                    Images = g.Key.Images,
                    Variants = g.Select(v => new ItemVariantDto
                    {
                        Color = v.SelectedColor,
                        Size = v.SelectedSizes.FirstOrDefault()?.Size,
                        Quantity = v.Quantity
                    }).ToList()
                }).ToList();

            return new GetOrder
            {
                OrderName = order.OrderName,
                OrderDate = order.OrderDate,
                Price = (double)order.Price,
                TotalAmount = (double)order.TotalAmount,
                Address = order.Address,
                PhoneNumber = order.PhoneNumber,
                Items = orderItemsDto
            };
        }

        public async Task<IEnumerable<OrderWithUserDto>> GetAllOrdersAsync()
        {
            var orders = await _context.Orders
                .AsNoTracking()
                .Include(o => o.OrderItems).ThenInclude(oi => oi.SelectedSizes)
                .Include(o => o.OrderItems).ThenInclude(oi => oi.Product)
                .ToListAsync();

            return orders.Select(o => new OrderWithUserDto
            {
                OrderId = o.Id,
                TotalAmount = (double)o.TotalAmount,
                CreatedAt = o.OrderDate,
                OrderName = o.OrderName,
                Phone = o.PhoneNumber,
                Address = o.Address,
                Status = o.Status,
                Items = o.OrderItems
                    .GroupBy(oi => new { oi.ProductId, oi.Price, oi.Product.Images })
                    .Select(g => new waves_project.Dtos.OrdersDto.OrderItemDto
                    {
                        ProductId = g.Key.ProductId,
                        Price = (double)g.Key.Price,
                        Images = g.Key.Images,
                        Variants = g.Select(v => new ItemVariantDto
                        {
                            Color = v.SelectedColor,
                            Size = v.SelectedSizes.FirstOrDefault()?.Size,
                            Quantity = v.Quantity
                        }).ToList()
                    }).ToList()
            }).ToList();
        }

        public async Task<bool> UpdateOrderAsync(int id, UpdateOrderDto updatedOrder)
        {
            var existingOrder = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.SelectedSizes)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (existingOrder == null) return false;

            if (existingOrder.Status.Trim().ToLower() == "completed")
            {
                foreach (var oldItem in existingOrder.OrderItems)
                {
                    string? oldSize = oldItem.SelectedSizes.FirstOrDefault()?.Size;
                    var dbVariant = await _context.ProductVariants
                        .FirstOrDefaultAsync(v => v.ProductId == oldItem.ProductId && v.Color == oldItem.SelectedColor && v.Size == oldSize);

                    if (dbVariant != null) dbVariant.Quantity += oldItem.Quantity;

                    var product = await _context.Products.FindAsync(oldItem.ProductId);
                    if (product != null)
                    {
                        product.SoldCount -= oldItem.Quantity;
                        product.Quantity += oldItem.Quantity;
                    }
                }
            }

            if (updatedOrder.Status.Trim().ToLower() == "completed")
            {
                foreach (var newItem in updatedOrder.Items)
                {
                    foreach (var variant in newItem.Variants)
                    {
                        var dbVariant = await _context.ProductVariants
                            .FirstOrDefaultAsync(v => v.ProductId == newItem.ProductId && v.Color == variant.Color && v.Size == variant.Size);

                        if (dbVariant == null) throw new Exception($"❌ المتغير غير موجود: المنتج #{newItem.ProductId}, اللون: {variant.Color}, المقاس: {variant.Size ?? "N/A"}.");
                        if (dbVariant.Quantity < variant.Quantity) throw new Exception($"❌ الكمية المطلوبة أكبر من المتوفرة: المنتج #{newItem.ProductId}, المتاح: {dbVariant.Quantity}, المطلوب: {variant.Quantity}");

                        dbVariant.Quantity -= variant.Quantity;
                    }

                    var product = await _context.Products.FindAsync(newItem.ProductId);
                    if (product != null)
                    {
                        int totalQtySold = newItem.Variants.Sum(v => v.Quantity);
                        product.SoldCount += totalQtySold;
                        product.Quantity -= totalQtySold;
                        product.StatusProduct = product.Quantity > 0 ? "Available" : "Out of Stock";
                    }
                }
            }

            existingOrder.OrderName = updatedOrder.OrderName;
            existingOrder.TotalAmount = (decimal)updatedOrder.TotalAmount;
            existingOrder.OrderDate = updatedOrder.OrderDate;
            existingOrder.Status = updatedOrder.Status;

            foreach (var item in existingOrder.OrderItems)
            {
                _context.OrderItemSizes.RemoveRange(item.SelectedSizes);
            }
            _context.OrderItems.RemoveRange(existingOrder.OrderItems);

            var newOrderItems = updatedOrder.Items.SelectMany(item =>
                item.Variants.Select(variant => new OrderItem
                {
                    ProductId = item.ProductId,
                    Quantity = variant.Quantity,
                    Price = (decimal)item.Price,
                    SelectedColor = variant.Color,
                    SelectedSizes = string.IsNullOrWhiteSpace(variant.Size)
                        ? new List<OrderItemSize>()
                        : new List<OrderItemSize> { new OrderItemSize { Size = variant.Size } },
                    OrderId = existingOrder.Id
                })
            ).ToList();

            existingOrder.OrderItems = newOrderItems;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .ThenInclude(oi => oi.SelectedSizes)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return false;

            if (order.Status.Trim().ToLower() == "completed")
            {
                foreach (var item in order.OrderItems)
                {
                    string? itemSize = item.SelectedSizes.FirstOrDefault()?.Size;
                    var dbVariant = await _context.ProductVariants
                        .FirstOrDefaultAsync(v => v.ProductId == item.ProductId && v.Color == item.SelectedColor && v.Size == itemSize);

                    if (dbVariant != null) dbVariant.Quantity += item.Quantity;

                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        product.SoldCount -= item.Quantity;
                        product.Quantity += item.Quantity;
                        product.StatusProduct = "Available";
                    }
                }
            }

            foreach (var item in order.OrderItems)
                _context.OrderItemSizes.RemoveRange(item.SelectedSizes);

            _context.OrderItems.RemoveRange(order.OrderItems);
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}