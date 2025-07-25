using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.EntityFrameworkCore;
using static EbiWiki5.Models.DTOs.SystemTopicName;

namespace EbiWiki5.Services
{
    public class TopicPageService : ITopicPageService
    {
        readonly AppDbContext _context;

        public TopicPageService(AppDbContext context)
        {
            _context = context;
        }

        // Load only system names - minimal query
        public async Task<List<SystemNameOnly>> GetSystemNames()
        {
            return await _context.Systems
                .Select(s => new SystemNameOnly
                {
                    SystemID = s.SystemID,
                    SystemName = s.SystemName
                })
                .AsNoTracking()
                .ToListAsync();
        }

        // Load only category names for a system
        public async Task<List<CategoryNameOnly>> GetCategoryNames(int systemId)
        {
            return await _context.Set<Category>()
                .Where(c => c.UnderSystemID == systemId)
                .Select(c => new CategoryNameOnly
                {
                    CategoryID = c.CategoryID,
                    CategoryName = c.CategoryName,
                    Description = c.CaregoryDescription
                })
                .AsNoTracking()
                .ToListAsync();
        }

        // Load only root topic names for a category
        public async Task<List<TopicNameOnly>> GetRootTopicNames(int categoryId)
        {
            return await _context.Set<Topic>()
                .Where(t => t.CategoryID == categoryId && t.ParentTopicId == null)
                .Select(t => new TopicNameOnly
                {
                    TopicID = t.TopicID,
                    TopicName = t.TopicName,
                    HasChildren = t.ChildTopics.Any(),
                    HasPages = t.Pages.Any()
                })
                .AsNoTracking()
                .ToListAsync();
        }

        // Load only child topic names for a parent topic
        public async Task<List<TopicNameOnly>> GetChildTopicNames(int parentTopicId)
        {
            return await _context.Set<Topic>()
                .Where(t => t.ParentTopicId == parentTopicId)
                .Select(t => new TopicNameOnly
                {
                    TopicID = t.TopicID,
                    TopicName = t.TopicName,
                    HasChildren = t.ChildTopics.Any(),
                    HasPages = t.Pages.Any()
                })
                .AsNoTracking()
                .ToListAsync();
        }

        // Load only page names for a topic
        public async Task<List<PageNameOnly>> GetPageNames(int topicId)
        {
            return await _context.Set<Pages>()
                .Where(p => p.TopicID == topicId)
                .Select(p => new PageNameOnly
                {
                    PageID = p.PageID,
                    Title = p.Title,
                    Version = p.Version,
                    IsActive = p.IsActive,
                    LastUpdatedAt = p.LastUpdatedAt
                })
                .AsNoTracking()
                .ToListAsync();
        }

        // Existing methods for actions
        public async Task<bool> HidePage(int pageId)
        {
            var page = await _context.Pages.FindAsync(pageId);
            if (page != null)
            {
                page.IsActive = !page.IsActive;
                page.LastUpdatedAt = DateTime.UtcNow;
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeletePage(int pageId)
        {
            var page = await _context.Pages.FindAsync(pageId);
            if (page != null)
            {
                _context.Pages.Remove(page);
                await _context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }

    // Lightweight DTOs for name-only queries
   
}