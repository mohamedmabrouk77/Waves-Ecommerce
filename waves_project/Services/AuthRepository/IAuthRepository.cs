using waves_project.Models;

namespace waves_project.Services.AuthRepository
{
    public interface IAuthRepository
    {
        public User Register(string username, string password, string email, string phone,string address);
        User Login(string email, string password);
        bool UserExists(string username);
    }
}
