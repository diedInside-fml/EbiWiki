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

        public async Task<List<Subscription>> GetSubscriptions(int pageIndex, int pageSize, string searchTerm)
        {
            var query = _context.Subscriptions.AsQueryable();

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
            return await _context.Subscriptions.Where(s => s.Email.Contains(searchTerm)).CountAsync();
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
