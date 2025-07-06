using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using waves_project.Dtos.ProductsDto;
using waves_project.Models;
using waves_project.Services.ProductRepository;

namespace waves_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductRepository _productRepo;

        public ProductController(IProductRepository repo)
        {
            _productRepo = repo;
        }
        [HttpGet("getallproducts")]
        public async Task<IActionResult> GetAllProducts()
        {
            var products = await _productRepo.GetAllProductsAsync();
            if(products == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(products);    
            }
        }

        [HttpGet("getproductbycategory")]
        public async Task<IActionResult> GetAll([FromQuery] string category)
        {
            var products = await _productRepo.GetAllAsync(category);
            return Ok(products);
        }

        [HttpGet("getproductby{id}")]
        public async Task<IActionResult> Get(int id)
        {
            var productDto = await _productRepo.GetByIdAsync(id);
            if (productDto == null)
                return NotFound();
            return Ok(productDto);
        }

        [HttpPost("addproduct")]
        public async Task<IActionResult> Create([FromForm]AddProductDto dto)
        {

            await _productRepo.AddAsync(dto);


            return Ok(new
            {
                message = "Product Added Successfully."
            });
        }

        [HttpDelete("deleteproduct{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            await _productRepo.DeleteAsync(id);
            return Ok(new
            {
                message = "Product Deleted Successfully."
            });
        }


        [HttpGet("top-selling")]
        public async Task<IActionResult> GetTopSellingProducts([FromQuery] int count = 5)
        {
            var products = await _productRepo.GetTopSellingProductsAsync(count);
            return Ok(products);
        }

        [HttpGet("last-products")]
        public async Task<IActionResult> GetLastFiveProductsAsync()
        {
            var products = await _productRepo.GetLastFiveProductsAsync();
            return Ok(products);
        }


        [HttpPut("updateproduct/{id}")]
        public async Task<IActionResult> UpdateProduct(int id, [FromForm] UpdateProductDto updateProductDto)
        {
            if (id <= 0)
                return BadRequest("Invalid Product ID.");

            if (updateProductDto == null)
                return BadRequest("Product data is required.");

            if (string.IsNullOrWhiteSpace(updateProductDto.Name))
                return BadRequest("Product name is required.");

            if (updateProductDto.Price <= 0)
                return BadRequest("Price must be greater than 0.");

            if (updateProductDto.Quantity < 0)
                return BadRequest("Quantity cannot be negative.");

            var result = await _productRepo.UpdateProductAsync(id, updateProductDto);

            if (!result)
                return NotFound("Product not found or invalid data.");

            return Ok("Product updated successfully.");
        }
    }
}
