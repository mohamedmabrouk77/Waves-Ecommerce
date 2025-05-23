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
                return BadRequest("Invalid input.");

            if (_authRepo.UserExists(dto.Username))
                return BadRequest("Username already exists.");

            if (!IsValidPhoneNumber(dto.PhoneNumber))
                return BadRequest("Phone number must be exactly 11 digits and contain only numbers.");

            var user = _authRepo.Register(dto.Username, dto.Password, dto.EmailAddress, dto.PhoneNumber, dto.Address);

            if (user == null)
                return BadRequest("Registration failed. Please check your input.");

            return Ok(new { message = "Registration successful." });
        }

        [HttpPost("login")]
        public IActionResult Login(LoginDto dto)
        {
            if (!ModelState.IsValid)
                return BadRequest("Invalid input.");

            var user = _authRepo.Login(dto.Email, dto.Password);
            if (user == null)
                return Unauthorized("Invalid credentials.");

            var token = _jwtService.GenerateToken(user);

            return Ok(new AuthResponseDto
            {
                Message = "Login successfully.",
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
