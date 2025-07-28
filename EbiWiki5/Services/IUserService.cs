using EbiWiki5.Models.Entities;

namespace EbiWiki5.Services
{
    public interface IUserService
    {
        Task<Users?> ValidateUserAccount(string email, string password);
    }
}
