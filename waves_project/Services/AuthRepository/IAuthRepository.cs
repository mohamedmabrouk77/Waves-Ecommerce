using waves_project.Dtos.UsersDto;
using waves_project.Models;

namespace waves_project.Services.AuthRepository
{
    public interface IAuthRepository
    {
        public User Register(string username, string password, string email, string phone,string address);
        public User Login(string email, string password);
        public List<GetUsers> GetAllUsers();
        bool UserExists(string username);
    }
}
