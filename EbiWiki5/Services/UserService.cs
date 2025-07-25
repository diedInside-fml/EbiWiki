using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EbiWiki5.Services
{
    public class UserService : IUserService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public UserService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }
        public async Task<UserAccount?> ValidateUserAccount(string email, string password)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.UserAccounts.FirstOrDefaultAsync(u => u.Email == email);

            if (user == null)
                return null;

            if (user.Password == password) 
                return user;

            return null;
        }
    }
}
