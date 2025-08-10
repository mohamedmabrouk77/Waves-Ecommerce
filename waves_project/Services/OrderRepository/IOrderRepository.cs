using waves_project.Dtos.OrdersDto;
using waves_project.Models;

namespace waves_project.Services.OrderRepository
{
    public interface IOrderRepository
    {
        public Task<Order> AddOrderAsync(AddOrderDto dto);
        public Task<GetOrder?> GetOrderByIdAsync(int id);
        public Task<IEnumerable<OrderWithUserDto>> GetAllOrdersAsync();
        public Task<bool> UpdateOrderAsync(int id,UpdateOrderDto updatedOrder);
        public Task<bool> DeleteOrderAsync(int orderId);

    }
}
