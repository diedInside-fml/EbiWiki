using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.EntityFrameworkCore;

namespace EbiWiki5.Services
{
    public class TopicPageService
    {
        readonly AppDbContext _context;

        public TopicPageService (AppDbContext context)
        {
            _context = context;
        }

        public async Task<List<Systems>> GetSystemData()
        {
            return await _context.Systems
                .Include(s => s.Categories)
                .ThenInclude(c => c.Topics)
                .ThenInclude(t => t.ChildTopics)
                .ThenInclude(ct => ct.Pages)
                .ToListAsync();
        }
    }
}
