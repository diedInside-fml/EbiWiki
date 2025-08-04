using EbiWiki5.Data;
using EbiWiki5.Models.Entities;
using Microsoft.Data.SqlClient;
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
            await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Attachment_deleteByPageID @id = {0}", new SqlParameter("@id", pageId));
            var rowsAffected = await context.Database.ExecuteSqlRawAsync(
                "EXEC dbo.usp_Pages_delete @id = {0}", new SqlParameter("@id", pageId));

            if (rowsAffected == 1)
            {
                return true;
            }
            return false;
        }

        public async Task<(int, bool)> DeleteTopic(string topicId)
        {
            var rowsAffected = 0;
            using var context = _contextFactory.CreateDbContext();
            await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Topic_RemoveParentTopicID @id", new SqlParameter("@id", topicId));
            rowsAffected += await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Topic_delete @id = {0}", new SqlParameter("@id", topicId));
            if (rowsAffected > 0)
            {
                return (rowsAffected, true);
            }
            return (rowsAffected, false);
        }

        public async Task< bool> DeleteCategory(string categoryId)
        {
            using var context = _contextFactory.CreateDbContext();
            var rowsAffected = await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Category_delete @id",
                new SqlParameter("@id", categoryId));
            if (rowsAffected > 0)
            {
                return (true);
            }
            return (false);
        }

        public async Task<bool> DeleteSystemType(string systemId)
        {
            using var context = _contextFactory.CreateDbContext();
            var rowsAffected = await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_SystemType_delete @id", new SqlParameter("@id", systemId)); 
            if (rowsAffected > 0)
            {
                return (true);
            }
            return (false);
        }

        public async Task<int> HideBulkPage(HashSet<string> itemIds)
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

            return successHiding;
        }

        public async Task<int> DeleteBulkPage(HashSet<string> itemIds)
        {
            int successDeleting = 0;
            //int failDeleting = 0;

            // Group by type
            var pages = new List<string>();
            var topics = new List<string>();
            var categories = new List<string>();
            var systems = new List<string>();

            foreach (var item in itemIds)
            {
                var parts = item.Split('-', 2);
                if (parts.Length != 2)
                {
                    _logger.LogWarning($"Invalid item format: {item}");
                    //failDeleting++;
                    continue;
                }

                var type = parts[0].Trim().ToLower();
                var id = parts[1].Trim();

                switch (type)
                {
                    case "page":
                        pages.Add(id);
                        break;
                    case "topic":
                        topics.Add(id);
                        break;
                    case "category":
                        categories.Add(id);
                        break;
                    case "system":
                        systems.Add(id);
                        break;
                    default:
                        _logger.LogWarning($"Unknown item type: {type}");
                        //failDeleting++;
                        break;
                }
            }

            // Delete pages first
            foreach (var id in pages)
            {
                try
                {
                    var success = await DeletePage(id);
                    if (success)
                        successDeleting++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error deleting page {id}");
                }
            }

            // Then topics
            foreach (var id in topics)
            {
                try
                {
                    var (count, success) = await DeleteTopic(id);
                    if (success)
                        successDeleting += count;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error deleting topic {id}");
                    //failDeleting++;
                }
            }

            // Then categories
            foreach (var id in categories)
            {
                try
                {
                    if (await DeleteCategory(id))
                        successDeleting++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error deleting category {id}");
                    //failDeleting++;
                }
            }

            // Then systems
            foreach (var id in systems)
            {
                try
                {
                    if (await DeleteSystemType(id))
                        successDeleting++;
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, $"Error deleting system {id}");
                    //failDeleting++;
                }
            }

            return (successDeleting);
        }
    }
}