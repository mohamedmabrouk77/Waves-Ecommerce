using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using waves_project.AppDbContext;
using waves_project.Dtos.UsersDto;
using waves_project.Models;
using System.Threading.Tasks;
using waves_project.Dtos;
using Microsoft.AspNetCore.Authorization;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using System.Text;
using CloudinaryDotNet;
using CloudinaryDotNet.Actions;

namespace waves_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly dbcontext _context;
        private readonly IConfiguration _config;
        private readonly Cloudinary _cloudinary;

        public AdminController(dbcontext context, IConfiguration config,Cloudinary cloudinary)
        {
            _context = context;
            _config = config;
            _cloudinary = cloudinary;
        }

        [HttpPost("loginadmin")]
        public IActionResult Login([FromBody] AdminLoginDto loginDto)
        {
            if (string.IsNullOrWhiteSpace(loginDto.UserName) || string.IsNullOrWhiteSpace(loginDto.Password))
                return BadRequest(new { message = "اسم المستخدم وكلمة المرور مطلوبان" });

            var admin = _context.Admins.FirstOrDefault(o =>
                o.UserName.ToLower() == loginDto.UserName.ToLower() &&
                o.Password == loginDto.Password);

            if (admin != null)
            {
                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_config["JWT:Key"]));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var claims = new[]
                {
                    new Claim(JwtRegisteredClaimNames.Sub, admin.UserName),
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim(ClaimTypes.Role, "Admin")
                };

                var token = new JwtSecurityToken(
                    issuer: _config["JWT:Issuer"],
                    audience: _config["JWT:Audience"],
                    claims: claims,
                    expires: DateTime.Now.AddHours(2),
                    signingCredentials: credentials);

                var generatedToken = new JwtSecurityTokenHandler().WriteToken(token);

                return Ok(new
                {
                    message = "تم تسجيل دخول المشرف بنجاح",
                    token = generatedToken
                });
            }

            return Unauthorized(new { message = "اسم المستخدم أو كلمة المرور غير صحيحة" });
        }

        [HttpPost("addcategories")]
        public async Task<IActionResult> AddCategory([FromForm] CategoryDto categoryDto)
        {
            if (categoryDto == null || string.IsNullOrWhiteSpace(categoryDto.Name))
                return BadRequest(new { message = "اسم الفئة مطلوب" });

            if (categoryDto.Image == null || categoryDto.Image.Length == 0)
                return BadRequest(new { message = "صورة الفئة مطلوبة" });

            string imageUrl = null;

            using var stream = categoryDto.Image.OpenReadStream();
            var uploadParams = new ImageUploadParams
            {
                File = new FileDescription(categoryDto.Image.FileName, stream),
                Folder = "dotnet_upload"
            };

            var uploadResult = await _cloudinary.UploadAsync(uploadParams);
            if (uploadResult.StatusCode != System.Net.HttpStatusCode.OK)
                return BadRequest(new { message = "فشل رفع الصورة" });

            imageUrl = uploadResult.SecureUrl.ToString();

            var category = new Category
            {
                Name = categoryDto.Name,
                ImageUrl = imageUrl
            };

            await _context.Categories.AddAsync(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تمت إضافة الفئة بنجاح", category });
        }






        [HttpPut("updatecategories/{id}")]
        public async Task<IActionResult> UpdateCategory(int id, [FromForm] CategoryDto categoryDto)
        {
            if (categoryDto == null || string.IsNullOrWhiteSpace(categoryDto.Name))
                return BadRequest(new { message = "اسم الفئة مطلوب" });

            var category = await _context.Categories.FindAsync(id);
            if (category == null)
                return NotFound(new { message = "الفئة غير موجودة" });

            category.Name = categoryDto.Name;

            if (categoryDto.Image != null && categoryDto.Image.Length > 0)
            {
                using var stream = categoryDto.Image.OpenReadStream();
                var uploadParams = new ImageUploadParams
                {
                    File = new FileDescription(categoryDto.Image.FileName, stream),
                    Folder = "dotnet_upload"
                };

                var uploadResult = await _cloudinary.UploadAsync(uploadParams);
                if (uploadResult.StatusCode != System.Net.HttpStatusCode.OK)
                    return BadRequest(new { message = "فشل رفع الصورة" });

                category.ImageUrl = uploadResult.SecureUrl.ToString();
            }

            _context.Categories.Update(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم تعديل الفئة بنجاح", category });
        }


        [HttpDelete("deletecategories/{id}")]
        public async Task<IActionResult> DeleteCategory(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound(new { message = "الفئة غير موجودة" });
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();

            return Ok(new { message = "تم حذف الفئة بنجاح" });
        }

        [HttpGet("getallcategories")]
        public async Task<IActionResult> GetAllCategories()
        {
            var categories = await _context.Categories
                .Select(c => new CategoryResponseDto
                {
                    id = c.Id,
                    Name = c.Name,
                    ImageUrl = c.ImageUrl
                })
                .ToListAsync();

            return Ok(categories);
        }
    }
}
