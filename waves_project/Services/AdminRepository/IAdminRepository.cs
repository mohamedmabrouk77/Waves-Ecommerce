using waves_project.Dtos;

namespace waves_project.Services.AdminRepository
{
    public interface IAdminRepository
    {
        public DashboardStatsDto GetDashboardStats();
        public void ResetDashboardStats();

    }
}
