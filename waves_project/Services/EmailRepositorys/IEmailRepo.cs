using waves_project.Dtos;
using waves_project.Models;

namespace waves_project.Services.EmailRepositorys
{
    public interface IEmailRepo
    {
        public Task<List<EmailDto>> GetAll();
        public Task AddEmail(EmailDto email);
    }
}
