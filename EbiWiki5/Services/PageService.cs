using EbiWiki5.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public class PageService : IPageService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ILogger<PageService> _logger;

        public PageService(IDbContextFactory<AppDbContext> contextFactory, ILogger<PageService> logger)
        {
            _contextFactory = contextFactory;
            _logger = logger;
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

            if (rowsAffected == 1)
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
                        using var context = _contextFactory.CreateDbContext();
                        var rowsAffected = await context.Database.ExecuteSqlRawAsync(
                        "EXEC dbo.usp_Pages_HidePage @PageID = {0}", id);

                        if (rowsAffected == 1)
                        {
                            success = true;
                        }
                        success = false;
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
    }
}
