using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EbiWiki5.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public SubscriptionService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        public async Task<bool> AddSubscription(string email)
        {
            using var context = _contextFactory.CreateDbContext();
            var user = await context.Subscriptions.AnyAsync(u => u.Email == email);

            if (user)
            {
                return false;
            }

            var subscription = new Subscription
            {
                Email = email,
                SubscribeAt = DateTime.Now,
                IsActive = true
            };

            context.Subscriptions.Add(subscription);  
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Subscription>> GetSubscriptions(int pageIndex, int pageSize, string searchTerm)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.Subscriptions.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(s => s.Email.Contains(searchTerm));
            }

            return await query
                .OrderByDescending(s => s.SubscribeAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalSubscriptions(string searchTerm)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Subscriptions.Where(s => s.Email.Contains(searchTerm)).CountAsync();
        }

        public async Task<bool> SwitchSubscriptionState(int id)
        {
            using var context = _contextFactory.CreateDbContext();
            var subscription = await context.Subscriptions.FindAsync(id);
            if (subscription != null)
            {
                subscription.IsActive = !subscription.IsActive;
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
