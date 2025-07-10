using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using waves_project.Dtos;
using waves_project.Services.AdminRepository;

namespace waves_project.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IAdminRepository _repo;

        public DashboardController(IAdminRepository repo)
        {
            _repo = repo;
        }

        [HttpGet("stats")]
        public ActionResult<DashboardStatsDto> GetStats()
        {
            var stats = _repo.GetDashboardStats();
            return Ok(stats);
        }

        [HttpPost("reset-dashboard")]
        public IActionResult ResetDashboardStats()
        {
            _repo.ResetDashboardStats();
            return Ok(new { Message = "Dashboard stats have been reset successfully." });
        }
    }
}
