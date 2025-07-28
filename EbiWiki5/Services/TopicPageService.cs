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
            //using var context = _contextFactory.CreateDbContext();
            //return await context.tbl_SystemType
            //    .Select(s => new SystemNameOnly
            //    {
            //        SystemID = s.systemTypeID,
            //        SystemName = s.systemName
            //    })
            //    .AsNoTracking()
            //    .ToListAsync();
            using var context = _contextFactory.CreateDbContext();

            var result = await context.tbl_SystemType
                .FromSqlRaw("EXEC usp_SystemType_getall")
                .AsNoTracking()
                .ToListAsync();

            // Manual projection to DTO
            return result.Select(s => new SystemNameOnly
            {
                SystemID = s.systemTypeID,
                SystemName = s.systemName
            }).ToList();
        }

        // Load only category names for a system
        public async Task<List<CategoryNameOnly>> GetCategoryNames(string systemId)
        {
            //using var context = _contextFactory.CreateDbContext();
            //return await context.Set<Category>()
            //    .Where(c => c.systemTypeID == systemId)
            //    .Select(c => new CategoryNameOnly
            //    {
            //        CategoryID = c.categoryID,
            //        CategoryName = c.categoryName,
            //        Description = c.categoryDescription.Length > 10
            //        ? c.categoryDescription.Substring(0, 10)
            //        : c.categoryDescription
            //    })
            //    .AsNoTracking()
            //    .ToListAsync();

            using var context = _contextFactory.CreateDbContext();

            var result = await context
                .Database
                .SqlQueryRaw<CategoryNameOnly>(
                    "EXEC usp_Category_getBySystemId @p0", systemId
                )
                .ToListAsync();

            return result;
        }

        // Load only root topic names for a category
        public async Task<List<TopicNameOnly>> GetRootTopicNames(string categoryId)
        {
            //using var context = _contextFactory.CreateDbContext();
            //return await context.Set<Topic>()
            //    .Where(t => t.categoryID == categoryId && t.parentTopicId == null)
            //    .Select(t => new TopicNameOnly
            //    {
            //        TopicID = t.topicID,
            //        TopicName = t.topicName,
            //        HasChildren = t.childTopics.Any(),
            //        HasPages = t.pages.Any()
            //    })
            //    .AsNoTracking()
            //    .ToListAsync();
            using var context = _contextFactory.CreateDbContext();

            return await context.Database
                .SqlQueryRaw<TopicNameOnly>(
                    "EXEC usp_Topic_GetRootTopicNames @p0", categoryId)
                .ToListAsync();
        }

        // Load only child topic names for a parent topic
        public async Task<List<TopicNameOnly>> GetChildTopicNames(string parentTopicId)
        {
            //using var context = _contextFactory.CreateDbContext();
            //return await context.Set<Topic>()
            //    .Where(t => t.parentTopicId == parentTopicId)
            //    .Select(t => new TopicNameOnly
            //    {
            //        TopicID = t.topicID,
            //        TopicName = t.topicName,
            //        HasChildren = t.childTopics.Any(),
            //        HasPages = t.pages.Any()
            //    })
            //    .AsNoTracking()
            //    .ToListAsync();

            using var context = _contextFactory.CreateDbContext();
            return await context.Database
                .SqlQueryRaw<TopicNameOnly>(
                    "EXEC usp_Topic_GetChildTopicNames @p0", parentTopicId)
                .ToListAsync();
        }

        // Load only page names for a topic
        public async Task<List<PageNameOnly>> GetPageNames(string topicId)
        {
            //using var context = _contextFactory.CreateDbContext();
            //return await context.Set<Pages>()
            //    .Where(p => p.topicID == topicId)
            //    .Select(p => new PageNameOnly
            //    {
            //        PageID = p.pageID,
            //        Version = p.version,
            //        IsActive = p.IsActive,
            //        LastUpdatedAt = p.lastUpdatedAt
            //    })
            //    .AsNoTracking()
            //    .ToListAsync();

            using var context = _contextFactory.CreateDbContext();
            return await context.Database
                .SqlQueryRaw<PageNameOnly>(
                    "EXEC usp_Page_GetPageNamesByTopic @p0", topicId)
                .ToListAsync();
        }

        // Existing methods for actions
        public async Task<bool> HidePage(string pageId)
        {
            using var context = _contextFactory.CreateDbContext();
            var page = await context.tbl_Pages.FindAsync(pageId);
            if (page != null)
            {
                page.IsActive = !page.IsActive;
                page.lastUpdatedAt = DateTime.UtcNow;
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }

        public async Task<bool> DeletePage(string pageId)
        {
            using var context = _contextFactory.CreateDbContext();
            var page = await context.tbl_Pages.FindAsync(pageId);
            if (page != null)
            {
                context.tbl_Pages.Remove(page);
                await context.SaveChangesAsync();
                return true;
            }
            return false;
        }
    }
}