using EbiWiki5.Models.Entities;

namespace EbiWiki5.Services
{
    public interface ISubscriptionService
    {
        Task<bool> AddSubscription(string email);
        Task<List<Subscription>> GetSubscriptions(int pageIndex, int pageSize);
        Task<int> GetTotalSubscriptions();
        Task<bool> SwitchSubscriptionState(int id);
    }
}
