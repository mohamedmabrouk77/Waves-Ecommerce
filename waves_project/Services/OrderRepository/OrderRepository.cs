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
                PhoneNumber = dto.PhoneNumber,
                UserId = dto.UserId,
                Status = dto.Status,
                OrderItems = dto.Items.Select(i => new OrderItem
                {
                    ProductId = i.ProductId,
                    Quantity = i.Quantity,
                    Price = i.Price,
                    SelectedColor = i.SelectedColor,

                    SelectedSizes = i.SelectedSizes.Select(size => new OrderItemSize
                    {
                        Size = size
                    }).ToList()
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
                        SelectedSizes = x.SelectedSizes.Select(s => s.Size).ToList()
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
                    .ThenInclude(oi => oi.SelectedSizes) 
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
                        SelectedColor = oi.SelectedColor,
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

            existingOrder.OrderName = updatedOrder.OrderName;
            existingOrder.TotalAmount = updatedOrder.TotalAmount;
            existingOrder.OrderDate = updatedOrder.OrderDate;
            existingOrder.UserId = updatedOrder.UserId;


            foreach (var item in existingOrder.OrderItems)
            {
                _context.OrderItemSizes.RemoveRange(item.SelectedSizes);
            }
            _context.OrderItems.RemoveRange(existingOrder.OrderItems);

            var newOrderItems = updatedOrder.Items.Select(x => new OrderItem
            {
                Price = x.Price,
                ProductId = x.ProductId,
                Quantity = x.Quantity,
                SelectedColor = x.SelectedColor,
                SelectedSizes = x.SelectedSizes.Select(size => new OrderItemSize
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
