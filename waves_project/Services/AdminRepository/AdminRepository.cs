using waves_project.AppDbContext;
using waves_project.Dtos;

namespace waves_project.Services.AdminRepository
{
    public class AdminRepository : IAdminRepository
    {
        private readonly dbcontext _context;

        public AdminRepository(dbcontext context)
        {
            _context = context;
        }

        public DashboardStatsDto GetDashboardStats()
        {
            var totalRevenue = _context.Orders.Sum(o => o.Price);
            var totalCustomers = _context.Users.Count();
            var totalProducts = _context.Products.Count();
            var totalTransactions = _context.Orders.Count();

            return new DashboardStatsDto
            {
                TotalRevenue = totalRevenue,
                TotalCustomers = totalCustomers,
                TotalProducts = totalProducts,
                TotalTransactions = totalTransactions
            };
        }


        public void ResetDashboardStats()
        {
            var allOrders = _context.Orders.ToList();
            _context.Orders.RemoveRange(allOrders);

            var allProducts = _context.Products.ToList();
            _context.Products.RemoveRange(allProducts);

            var allUsers = _context.Users.ToList();
            _context.Users.RemoveRange(allUsers);

            var allAdmins = _context.Admins.ToList();
            _context.Admins.RemoveRange(allAdmins);

            _context.SaveChanges();
        }


    }
}
