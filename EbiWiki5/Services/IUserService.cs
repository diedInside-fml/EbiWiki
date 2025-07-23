using EbiWiki5.Models.Entities;

namespace EbiWiki5.Services
{
    public interface IUserService
    {
        Task<UserAccount?> ValidateUserAccount(string email, string password);
    }
}
