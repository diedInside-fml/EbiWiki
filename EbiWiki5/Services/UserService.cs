using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EbiWiki5.Services
{
    public class UserService : IUserService
    {
        private readonly AppDbContext _context;

        public UserService (AppDbContext context)
        {
            _context = context;
        }
        public async Task<UserAccount?> ValidateUserAccount(string email, string password)
        {
            var user = await _context.UserAccounts.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return null;

            if (user.Password == password) 
                return user;

            return null;
        }
    }
}
