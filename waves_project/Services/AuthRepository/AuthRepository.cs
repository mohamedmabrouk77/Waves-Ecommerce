using waves_project.AppDbContext;
using waves_project.Dtos.UsersDto;
using waves_project.Models;
using waves_project.Services.AuthRepository;

public class AuthRepository : IAuthRepository
{
    private readonly dbcontext _context;

    public AuthRepository(dbcontext context)
    {
        _context = context;
    }

    public User Register(string username, string password, string email, string phone, string address)
    {
        if (!IsValidPhoneNumber(phone))
            return null;

        var passwordHash = CreatePasswordHash(password); // returns base64 string

        var user = new User
        {
            FullName = username,
            PasswordHash = passwordHash, // ✅ now storing as string
            Email = email,
            Phone = phone,
            Address = address
        };

        _context.Users.Add(user);
        _context.SaveChanges();

        return user;
    }

    public User Login(string email, string password)
    {
        var user = _context.Users.SingleOrDefault(x => x.Email == email);
        if (user == null || !VerifyPasswordHash(password, user.PasswordHash))
            return null;

        return user;
    }

    public List<GetUsers> GetAllUsers()
    {
        var result = _context.Users.Select(x => new GetUsers
        {
            Id = x.Id,
            FullName = x.FullName,
            Email = x.Email,    
            Phone = x.Phone,
            Address = x.Address
        }).ToList();

        return result;
    }

    private string CreatePasswordHash(string password)
    {
        using (var sha256 = System.Security.Cryptography.SHA256.Create())
        {
            var hashBytes = sha256.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(hashBytes); // ✅ string hash
        }
    }

    private bool VerifyPasswordHash(string password, string storedHash)
    {
        var computedHash = CreatePasswordHash(password);
        return storedHash == computedHash;
    }

    private bool IsValidPhoneNumber(string phone)
    {
        return phone.Length == 11 && phone.All(char.IsDigit);
    }

    public bool UserExists(string username)
    {
        return _context.Users.Any(x => x.FullName == username);
    }
}
