using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using waves_project.Dtos;
using waves_project.Services.EmailRepositorys;

namespace waves_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmailController : ControllerBase
    {
        private readonly IEmailRepo _repo;

        public EmailController(IEmailRepo repo)
        {
            _repo = repo;
        }

        [HttpGet("getemail")]
        public async Task<IActionResult> GetAll()
        {
            var result = await _repo.GetAll();
            if(result == null)
            {
                return NotFound();
            }
            else
            {
                return Ok(result);
            }
        }

        [HttpPost("addemail")]
        public async Task<IActionResult> AddEmail(EmailDto dto)
        {
            try
            {
                await _repo.AddEmail(dto);
                return Ok(new
                {
                    message = "تم تسجيل الايميل بنجاح"
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new
                {
                    message = "حدث خطأ اثناء التسجيل"
                });
            }
        }
    }
}
