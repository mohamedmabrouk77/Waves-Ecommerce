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

            var order = new Order
            {
                OrderName = dto.OrderName,
                OrderDate = dto.OrderDate,
                Price = dto.Price,
                TotalAmount = dto.TotalAmount,
                Address = dto.Address,
                PhoneNumber = dto.PhoneNumber, // ➕ Add this
                UserId = dto.UserId,
                Status = dto.Status,
                OrderItems = dto.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    SelectedColor = i.SelectedColor,
                    SelectedSize = i.SelectedSize
                }).ToList()
            };

            _context.Orders.Add(order);
            await _context.SaveChangesAsync();
            return order;
        }


        public async Task<AddOrderDto?> GetOrderByIdAsync(int id)
        {
            return await _context.Orders
                .Where(oi => oi.Id == id)
                .Select(oi => new AddOrderDto
                {
                    TotalAmount = oi.TotalAmount,
                    Items = oi.OrderItems.Select(x => new OrderItemDto
                    {
                        Price = x.Price,
                        Quantity = x.Quantity,
                        ProductId = x.ProductId,
                        SelectedColor = x.SelectedColor,
                        SelectedSize = x.SelectedSize,
                    }).ToList(),
                })
                .FirstOrDefaultAsync();
        }

        public async Task<IEnumerable<OrderWithUserDto>> GetOrdersByUserAsync(int userId)
        {
            return await _context.Orders
                .Where(o => o.UserId == userId)
                .Include(o => o.User)
                .Include(o => o.OrderItems)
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
                        SelectedColor = oi.SelectedColor,
                        SelectedSize = oi.SelectedSize
                    }).ToList()
                })
                .ToListAsync();
        }

        // New method: Get all orders
        public async Task<IEnumerable<OrderWithUserDto>> GetAllOrdersAsync()
        {
            return await _context.Orders
                .Include(o => o.User)
                .Include(o => o.OrderItems)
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
                        SelectedColor = oi.SelectedColor,
                        SelectedSize = oi.SelectedSize
                    }).ToList()
                })
                .ToListAsync();
        }

        // New method: Update an existing order
        public async Task<bool> UpdateOrderAsync(Order updatedOrder)
        {
            var existingOrder = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == updatedOrder.Id);

            if (existingOrder == null)
                return false;

            // Update order properties
            existingOrder.TotalAmount = updatedOrder.TotalAmount;
            existingOrder.OrderDate = updatedOrder.OrderDate;
            existingOrder.UserId = updatedOrder.UserId;

            // Update order items - simple approach: remove all old items and add new ones
            _context.OrderItems.RemoveRange(existingOrder.OrderItems);

            existingOrder.OrderItems = updatedOrder.OrderItems;

            await _context.SaveChangesAsync();
            return true;
        }

        // New method: Delete an order by Id
        public async Task<bool> DeleteOrderAsync(int orderId)
        {
            var order = await _context.Orders
                .Include(o => o.OrderItems)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return false;

            _context.OrderItems.RemoveRange(order.OrderItems);
            _context.Orders.Remove(order);

            await _context.SaveChangesAsync();
            return true;
        }
    }
}
