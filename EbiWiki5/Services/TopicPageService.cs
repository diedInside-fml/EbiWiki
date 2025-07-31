using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Microsoft.Extensions.Logging;
using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public class TopicPageService : ITopicPageService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ILogger<TopicPageService> _logger;

        public TopicPageService(IDbContextFactory<AppDbContext> contextFactory, ILogger<TopicPageService> logger)
        {
            _contextFactory = contextFactory;
            _logger = logger;
        }

        // Load only system names - minimal query
        public async Task<List<SystemNameOnly>> GetSystemNames()
        {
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
            using var context = _contextFactory.CreateDbContext();

            return await context.Database
                .SqlQueryRaw<TopicNameOnly>(
                    "EXEC usp_Topic_GetRootTopicNames @p0", categoryId)
                .ToListAsync();
        }

        // Load only child topic names for a parent topic
        public async Task<List<TopicNameOnly>> GetChildTopicNames(string parentTopicId)
        {
            using var context = _contextFactory.CreateDbContext();
            return await context.Database
                .SqlQueryRaw<TopicNameOnly>(
                    "EXEC usp_Topic_GetChildTopicNames @p0", parentTopicId)
                .ToListAsync();
        }

        // Load only page names for a topic
        public async Task<List<PageNameOnly>> GetPageNames(string topicId)
        {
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
            var rowsAffected = await context.Database.ExecuteSqlRawAsync(
            "EXEC dbo.usp_Pages_HidePage @PageID = {0}", pageId);

            if(rowsAffected == 1)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> DeletePage(string pageId)
        {
            using var context = _contextFactory.CreateDbContext();
            var rowsAffected = await context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.usp_Pages_delete @id = {0}", pageId);

            if (rowsAffected == 1)
            {
                return true;
            }
            return false;
        }

        public async Task<bool> DeleteTopic(string topicId)
        {
            using var context = _contextFactory.CreateDbContext();
            var rowsAffected = await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Topic_DeleteByParentTopicID @id", topicId);
            rowsAffected += await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Topic_delete @id = {0}", topicId);
            if (rowsAffected > 0)
            {
                return true;
            }
            return false;
        }

        //public async Task<bool> DeleteCategory(string categoryId)
        //{
        //    using var context = _contextFactory.CreateDbContext();
        //    var rowsAffected = await context.Database.ExecuteSqlRawAsync(
        //        "EXEC usp_Topic_DeleteByParentTopicID @id", topicId);
        //    rowsAffected += await context.Database.ExecuteSqlRawAsync(
        //        "EXEC usp_Topic_delete @id = {0}", topicId);
        //}

        public async Task<(int, int )> HideBulkPage(HashSet<string> itemIds)
        {
            int successHiding = 0;
            int failHiding = 0;

            foreach (var item in itemIds)
            {
                var parts = item.Split('-', 2); // limit split to 2 parts
                if (parts.Length != 2)
                {
                    _logger.LogWarning($"Invalid item format: {item}");
                    failHiding++;
                    continue;
                }
                _logger.LogWarning($"Item: {item}");

                var type = parts[0].Trim().ToLower();
                var id = parts[1].Trim();

                try
                {
                    bool success = false;

                    if (type == "page") 
                    {
                        success = await HidePage(id);
                    }

                    if (success)
                        successHiding++;
                    else
                        failHiding++;
                }
                catch
                {
                    failHiding++;
                }
            }

            return (successHiding, failHiding);
        }

        public async Task<(int, int)> DeleteBulkPage(HashSet<string> itemIds)
        {
            int successDeleting = 0;
            int failDeleting = 0;

            foreach (var item in itemIds)
            {
                var parts = item.Split('-', 2); // limit split to 2 parts
                if (parts.Length != 2)
                {
                    _logger.LogWarning($"Invalid item format: {item}");
                    failDeleting++;
                    continue;
                }
                _logger.LogWarning($"Item: {item}");

                var type = parts[0].Trim().ToLower();
                var id = parts[1].Trim();

                try
                {
                    bool success = false;

                    if (type == "page")
                    {
                        success = await DeletePage(id);
                    }

                    if (success)
                        successDeleting++;
                    else
                        failDeleting++;
                }
                catch
                {
                    failDeleting++;
                }
            }

            return (successDeleting, failDeleting);
        }
    }
}