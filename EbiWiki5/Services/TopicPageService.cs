using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.EntityFrameworkCore;
using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public class TopicPageService : ITopicPageService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;

        public TopicPageService(IDbContextFactory<AppDbContext> contextFactory)
        {
            _contextFactory = contextFactory;
        }

        // Load only system names - minimal query
        public async Task<List<SystemNameOnly>> GetSystemNames()
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Systems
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
            using var context = _contextFactory.CreateDbContext();
            return await context.Set<Category>()
                .Where(c => c.UnderSystemID == systemId)
                .Select(c => new CategoryNameOnly
                {
                    CategoryID = c.CategoryID,
                    CategoryName = c.CategoryName,
                    Description = c.CaregoryDescription.Length > 10
                    ? c.CaregoryDescription.Substring(0, 10)
                    : c.CaregoryDescription
                })
                .AsNoTracking()
                .ToListAsync();
        }

        // Load only root topic names for a category
        public async Task<List<TopicNameOnly>> GetRootTopicNames(int categoryId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Set<Topic>()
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
            using var context = _contextFactory.CreateDbContext();
            return await context.Set<Topic>()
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
            using var context = _contextFactory.CreateDbContext();
            return await context.Set<Pages>()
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
            using var context = _contextFactory.CreateDbContext();
            var page = await context.Pages.FindAsync(pageId);
            if (page != null)
            {
                page.IsActive = !page.IsActive;
                page.LastUpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeletePage(int pageId)
        {
            using var context = _contextFactory.CreateDbContext();
            var page = await context.Pages.FindAsync(pageId);
            if (page != null)
            {
                context.Pages.Remove(page);
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}