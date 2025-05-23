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

        [HttpGet("getallproduct")]
        public async Task<IActionResult> GetAll()
        {
            var productsDto = await _productRepo.GetAllAsync();
            return Ok(productsDto);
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
        public async Task<IActionResult> Create(ProductDto dto)
        {

            await _productRepo.AddAsync(dto);


            return Ok(new
            {
                message = "Product Added Successfully."
            });
        }

        [HttpPut("updateproduct{id}")]
        public async Task<IActionResult> Update(int id,ProductDto dto)
        {

            await _productRepo.UpdateAsync(id,dto);
            return Ok(new
            {
                message = "Product Updated Successfully."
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
    }
}
