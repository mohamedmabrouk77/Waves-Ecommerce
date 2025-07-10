using Microsoft.AspNetCore.Mvc;
using waves_project.AppDbContext;
using waves_project.Dtos.UsersDto;
using waves_project.Models;
using waves_project.Services.AdminRepository;

namespace waves_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly dbcontext _context;

        public AdminController(dbcontext context)
        {
            _context = context;
        }

        [HttpPost("loginadmin")]
        public IActionResult Login([FromBody] AdminLoginDto loginDto)
        {
            var x = _context.Admins.FirstOrDefault(o => o.UserName == loginDto.UserName && o.Password == loginDto.Password);
            if (x != null)
            {
                return Ok(new
                {
                    message = "تم تسجيل دخول المشرف بنجاح",
                });
            }

            return NotFound(new { message = "اسم المستخدم أو كلمة المرور غير صحيحة" });
        }
    }
}
