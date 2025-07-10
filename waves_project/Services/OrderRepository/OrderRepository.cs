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
            var user = await _context.Users.FindAsync(dto.UserId);
            if (user == null)
                throw new KeyNotFoundException("User not found.");

            if (!decimal.TryParse(dto.Price.ToString(), out _))
                throw new ArgumentException("لا يمكن إضافة حروف في السعر.");

            if (!decimal.TryParse(dto.TotalAmount.ToString(), out _))
                throw new ArgumentException("لا يمكن إضافة حروف في إجمالي السعر.");

            foreach (var item in dto.Items)
            {
                if (!decimal.TryParse(item.Price.ToString(), out _))
                    throw new ArgumentException("لا يمكن إضافة حروف في سعر المنتج.");
            }

            var order = new Order
            {
                OrderName = dto.OrderName,
                OrderDate = dto.OrderDate,
                Price = dto.Price,
                TotalAmount = dto.TotalAmount,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber,
                UserId = dto.UserId,
                Status = dto.Status,
                OrderItems = dto.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    SelectedColor = string.Join(",", i.SelectedColor),
                    SelectedSizes = i.SelectedSizes.Select(size => new OrderItemSize
                    {
                        Size = size
                    }).ToList()
                }).ToList()
            };

            _context.Orders.Add(order);

            if (dto.Status.Trim().ToLower() == "completed")
            {
                foreach (var item in dto.Items)
                {
                    var product = await _context.Products.FindAsync(item.ProductId);
                    if (product != null)
                    {
                        product.SoldCount += item.Quantity;
                    }
                }
            }

            await _context.SaveChangesAsync();
            return order;
        }

        public async Task<AddOrderDto?> GetOrderByIdAsync(int id)
        {
            var result = await _context.Orders
                .Include(x => x.OrderItems)
                .ThenInclude(x => x.Product)
                .Where(oi => oi.Id == id)
                .Select(oi => new AddOrderDto
                {
                    OrderName = oi.OrderName,
                    Price = oi.Price,
                    TotalAmount = oi.TotalAmount,
                    Address = oi.Address,
                    PhoneNumber = oi.PhoneNumber,
                    UserId = oi.UserId,
                    Items = oi.OrderItems.Select(x => new OrderItemDto
                    {
                        Images = x.Product.Images,
                        Price = x.Price,
                        Quantity = x.Quantity,
                        ProductId = x.ProductId,
                        SelectedColor = string.IsNullOrWhiteSpace(x.SelectedColor)
                            ? new List<string>()
                            : x.SelectedColor.Split(",", StringSplitOptions.None).ToList(),
                        SelectedSizes = x.SelectedSizes.Select(s => s.Size).ToList()
                    }).ToList(),
                })
                .FirstOrDefaultAsync();

            return result;
        }

        public async Task<IEnumerable<OrderWithUserDto>> GetOrdersByUserAsync(int userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.SelectedSizes)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Select(o => new OrderWithUserDto
                {
                    OrderId = o.Id,
                    TotalAmount = o.TotalAmount,
                    CreatedAt = o.OrderDate,
                    UserFullName = o.User.FullName,
                    UserEmail = o.User.Email,
                    Items = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        ProductId = oi.ProductId,
                        Quantity = oi.Quantity,
                        Price = oi.Price,
                        Images = oi.Product.Images,
                        SelectedColor = string.IsNullOrWhiteSpace(oi.SelectedColor)
                            ? new List<string>()
                            : oi.SelectedColor.Split(",", StringSplitOptions.None).ToList(),
                        SelectedSizes = oi.SelectedSizes.Select(s => s.Size).ToList()
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<IEnumerable<OrderWithUserDto>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.SelectedSizes)
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.Product)
                .Select(o => new OrderWithUserDto
                {
                    OrderId = o.Id,
                    TotalAmount = o.TotalAmount,
                    CreatedAt = o.OrderDate,
                    UserFullName = o.User.FullName,
                    UserEmail = o.User.Email,
                    OrderName = o.OrderName,
                    Phone = o.PhoneNumber,
                    Address = o.Address,
                    Status = o.Status,
                    Items = o.OrderItems.Select(oi => new OrderItemDto
                    {
                        ProductId = oi.ProductId,
                        Quantity = oi.Quantity,
                        Price = oi.Price,
                        Images = oi.Product.Images,
                        SelectedColor = string.IsNullOrWhiteSpace(oi.SelectedColor)
                            ? new List<string>()
                            : oi.SelectedColor.Split(",", StringSplitOptions.None).ToList(),
                        SelectedSizes = oi.SelectedSizes.Select(s => s.Size).ToList()
                    }).ToList()
                })
                .ToListAsync();
        }

        public async Task<bool> UpdateOrderAsync(int id, UpdateOrderDto updatedOrder)
        {
            var existingOrder = await _context.Orders
                .Include(o => o.OrderItems)
                    .ThenInclude(oi => oi.SelectedSizes)
                .FirstOrDefaultAsync(o => o.Id == id);

            if (existingOrder == null)
                return false;

            if (!decimal.TryParse(updatedOrder.TotalAmount.ToString(), out _))
                throw new ArgumentException("لا يمكن إضافة حروف في إجمالي السعر.");

            foreach (var item in updatedOrder.Items)
            {
                if (!decimal.TryParse(item.Price.ToString(), out _))
                    throw new ArgumentException("لا يمكن إضافة حروف في سعر المنتج.");
            }

            existingOrder.OrderName = updatedOrder.OrderName;
            existingOrder.TotalAmount = updatedOrder.TotalAmount;
            existingOrder.OrderDate = updatedOrder.OrderDate;
            existingOrder.UserId = updatedOrder.UserId;
            existingOrder.Status = updatedOrder.Status;

            foreach (var item in existingOrder.OrderItems)
            {
                _context.OrderItemSizes.RemoveRange(item.SelectedSizes);
            }
            _context.OrderItems.RemoveRange(existingOrder.OrderItems);

            var newOrderItems = updatedOrder.Items.Select(i => new OrderItem
            {
                ProductId = i.ProductId,
                Quantity = i.Quantity,
                Price = i.Price,
                SelectedColor = string.Join(",", i.SelectedColor),
                SelectedSizes = i.SelectedSizes.Select(size => new OrderItemSize
                {
                    Size = size
                }).ToList(),
                OrderId = existingOrder.Id
            }).ToList();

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

            foreach (var item in order.OrderItems)
                _context.OrderItemSizes.RemoveRange(item.SelectedSizes);

            _context.OrderItems.RemoveRange(order.OrderItems);
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
