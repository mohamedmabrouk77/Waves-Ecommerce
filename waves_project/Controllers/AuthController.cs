using Microsoft.AspNetCore.Mvc;
using waves_project.Dtos.UsersDto;
using waves_project.JwtServices;
using waves_project.Models;
using waves_project.Services.AuthRepository;

namespace waves_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IAuthRepository _authRepo;
        private readonly JwtService _jwtService;

        public AuthController(IAuthRepository authRepo, JwtService jwtService)
        {
            _authRepo = authRepo;
            _jwtService = jwtService;
        }

        [HttpPost("register")]
        public IActionResult Register(RegisterDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "البيانات المدخلة غير صالحة." });

            if (_authRepo.UserExists(dto.Username))
                return BadRequest(new { message = "اسم المستخدم مستخدم من قبل." });

            if (!IsValidPhoneNumber(dto.PhoneNumber))
                return BadRequest(new { message = "رقم الهاتف يجب أن يتكون من 11 رقمًا ويحتوي على أرقام فقط." });

            var user = _authRepo.Register(dto.Username, dto.Password, dto.EmailAddress, dto.PhoneNumber, dto.Address);

            if (user == null)
                return BadRequest(new { message = "فشل في عملية التسجيل. تحقق من البيانات وحاول مرة أخرى." });

            return Ok(new { message = "تم التسجيل بنجاح." });
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest(new { message = "البيانات المدخلة غير صالحة." });

            var user = _authRepo.Login(dto.Email, dto.Password);
            if (user == null)
                return Unauthorized(new { message = "البريد الإلكتروني أو كلمة المرور غير صحيحة." });

            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponseDto
            {
                Message = "تم تسجيل الدخول بنجاح.",
                Token = token
            });
        }

        [HttpGet("getallusers")]
        public ActionResult<List<User>> GetAllUsers()
        {
            var users = _authRepo.GetAllUsers();
            return Ok(users);
        }

        private bool IsValidPhoneNumber(string phone)
        {
            return phone.Length == 11 && phone.All(char.IsDigit);
        }
    }
}
