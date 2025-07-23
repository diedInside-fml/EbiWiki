using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EbiWiki5.Services
{
    public class SubscriptionService : ISubscriptionService
    {
        public readonly AppDbContext _context;

        public SubscriptionService (AppDbContext context)
        {
            _context = context;
        }

        public async Task<bool> AddSubscription(string email)
        {
            var user = await _context.Subscriptions.AnyAsync(u => u.Email == email);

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

            _context.Subscriptions.Add(subscription);  
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<List<Subscription>> GetSubscriptions(int pageIndex, int pageSize)
        {
            return await _context.Subscriptions
                .OrderByDescending(s => s.SubscribeAt)
                .Skip((pageIndex - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<int> GetTotalSubscriptions()
        {
            return await _context.Subscriptions.CountAsync();
        }

        public async Task<bool> SwitchSubscriptionState(int id)
        {
            var subscription = await _context.Subscriptions.FindAsync(id);
            if (subscription != null)
            {
                subscription.IsActive = !subscription.IsActive;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}
