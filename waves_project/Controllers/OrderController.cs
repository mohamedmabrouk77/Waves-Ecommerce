using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using waves_project.Dtos.OrdersDto;
using waves_project.Models;
using waves_project.Services.OrderRepository;

namespace waves_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    ////
    public class OrderController : ControllerBase
    {
        private readonly IOrderRepository _orderRepo;

        public OrderController(IOrderRepository repo)
        {
            _orderRepo = repo;
        }

        [HttpPost("addorder")]
        public async Task<IActionResult> CreateOrder(AddOrderDto dto)
        {
            try
            {
                await _orderRepo.AddOrderAsync(dto);
                return Ok(new
                {
                    message = "Order Added Successfully."
                });
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }


        [HttpGet("getorderby{id}")]
        public async Task<IActionResult> GetOrder(int id)
        {
            var order = await _orderRepo.GetOrderByIdAsync(id);
            return order is null ? NotFound() : Ok(order);
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetOrdersByUser(int userId)
        {
            var orders = await _orderRepo.GetOrdersByUserAsync(userId);
            return Ok(orders);
        }

        // New endpoint: Get all orders
        [HttpGet("GetallOrder")]
        public async Task<IActionResult> GetAllOrders()
        {
            var orders = await _orderRepo.GetAllOrdersAsync();
            return Ok(orders);
        }

        // New endpoint: Update order by id
        [HttpPut("updateorderby{id}")]
        public async Task<IActionResult> UpdateOrder(int id,UpdateOrderDto dto)
        {

            var result = await _orderRepo.UpdateOrderAsync(id,dto);
            if (!result)
                return NotFound();

            return Ok(new
            {
                message = "Order Updated Successfully."
            });
        }

        // New endpoint: Delete order by id
        [HttpDelete("deleteorderby{id}")]
        public async Task<IActionResult> DeleteOrder(int id)
        {
            var result = await _orderRepo.DeleteOrderAsync(id);
            if (!result)
                return NotFound();

            return Ok(new
            {
                message = "Order Deleted Successfully"
            });
        }
    }
}
