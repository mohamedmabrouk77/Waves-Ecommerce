using Microsoft.EntityFrameworkCore;
using waves_project.AppDbContext;
using waves_project.Dtos;
using waves_project.Models;

namespace waves_project.Services.EmailRepositorys
{
    public class EmailRepo : IEmailRepo
    {
        private readonly dbcontext _context;

        public EmailRepo(dbcontext context)
        {
            _context = context;
        }

        public async Task AddEmail(EmailDto email)
        {
            var result = new Email
            {
                EmailAddress = email.Email,
            };
            await _context.Emails.AddAsync(result);
            await _context.SaveChangesAsync();
        }

        public async Task<List<EmailDto>> GetAll()
        {
            return await _context.Emails
                .Select(email => new EmailDto
                {
                    Email = email.EmailAddress
                })
                .ToListAsync();
        }
    }
}
