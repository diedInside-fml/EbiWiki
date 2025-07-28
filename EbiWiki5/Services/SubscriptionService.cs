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
            var user = await context.tbl_Subscription.AnyAsync(u => u.email == email);

            if (user)
            {
                return false;
            }

            var subscription = new Subscription
            {
                email = email,
                subscribeAt = DateTime.Now,
                IsActive = true
            };

            context.tbl_Subscription.Add(subscription);  
            await context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Subscription>> GetSubscriptions(int pageIndex, int pageSize, string searchTerm)
        {
            using var context = _contextFactory.CreateDbContext();
            var query = context.tbl_Subscription.AsQueryable();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(s => s.email.Contains(searchTerm));
            }

            return await query
                .OrderByDescending(s => s.subscribeAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalSubscriptions(string searchTerm)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.tbl_Subscription.Where(s => s.email.Contains(searchTerm)).CountAsync();
        }

        public async Task<bool> SwitchSubscriptionState(string id)
        {
            using var context = _contextFactory.CreateDbContext();
            var subscription = await context.tbl_Subscription.FindAsync(id);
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
