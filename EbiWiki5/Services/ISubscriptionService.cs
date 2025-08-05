using EbiWiki5.Models.Entities;

namespace EbiWiki5.Services
{
    public interface ISubscriptionService
    {
        Task<bool> AddSubscription(string email);
        Task<List<Subscription>> GetSubscriptions(int pageIndex, int pageSize, string searchTerm);
        Task<int> GetTotalSubscriptions(string searchTerm);
        Task<bool> SwitchSubscriptionState(string id);
        Task<List<Subscription>> GetActiveSubscribers();
    }
}
