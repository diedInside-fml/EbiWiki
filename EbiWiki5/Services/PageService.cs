using EbiWiki5.Data;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using EbiWiki5.Models.DTOs.Pages;
using System.Data;
using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public class PageService : IPageService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ILogger<PageService> _logger;
        private readonly AppDbContext _context;

        public PageService(IDbContextFactory<AppDbContext> contextFactory, ILogger<PageService> logger, AppDbContext context)
        {
            _contextFactory = contextFactory;
            _logger = logger;
            _context = context;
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

        public async Task<string?> SaveNewPageAsync(CreateNewPageDTO dto)
        {
            using var cmd = await _context.CreateStoredProcedureCommandAsync("usp_Pages_save");

            cmd.Parameters.AddWithValue("@PageID", DBNull.Value);
            cmd.Parameters.AddWithValue("@TopicID", dto.TopicID);
            cmd.Parameters.AddWithValue("@Content", dto.Content);
            cmd.Parameters.AddWithValue("@Version", DBNull.Value);
            cmd.Parameters.AddWithValue("@CreatedBy", dto.CreatedBy);
            cmd.Parameters.AddWithValue("@LastUpdatedBy", dto.CreatedBy);
            cmd.Parameters.AddWithValue("@IsActive", true);
            cmd.Parameters.AddWithValue("@IsHidden", false);
            cmd.Parameters.AddWithValue("@new", true);

            var newIdParam = new SqlParameter("@new_id", SqlDbType.Char, 15)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(newIdParam);

            await cmd.ExecuteNonQueryAsync();
            return newIdParam.Value?.ToString();
        }

        public async Task<string?> UpdateEditedPageAsync(EditPageDTO dto)
        {
            using var cmd = await _context.CreateStoredProcedureCommandAsync("usp_Pages_save");

            cmd.Parameters.AddWithValue("@PageID", dto.PageID);
            cmd.Parameters.AddWithValue("@TopicID", dto.TopicID);
            cmd.Parameters.AddWithValue("@Content", dto.Content);
            cmd.Parameters.AddWithValue("@Version", DBNull.Value);
            cmd.Parameters.AddWithValue("@CreatedBy", DBNull.Value);
            cmd.Parameters.AddWithValue("@LastUpdatedBy", dto.LastUpdateBy);
            cmd.Parameters.AddWithValue("@IsActive", dto.isActive);
            cmd.Parameters.AddWithValue("@IsHidden", dto.isHidden);
            cmd.Parameters.AddWithValue("@new", 0);

            var newIdParam = new SqlParameter("@new_id", SqlDbType.Char, 15)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(newIdParam);

            await cmd.ExecuteNonQueryAsync();
            return newIdParam.Value?.ToString();
        }

        public async Task<PageDTO?> GetPageByIdAsync(string id)
        {
            using var cmd = await _context.CreateStoredProcedureCommandAsync("usp_Pages_getone");
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new PageDTO
                {
                    PageID = reader["pageID"]?.ToString() ?? string.Empty,
                    TopicID = reader["topicID"]?.ToString() ?? string.Empty,
                    Content = reader["content"]?.ToString() ?? string.Empty,
                    Version = reader["version"]?.ToString() ?? string.Empty,
                    CreatedAt = reader["createdAt"] != DBNull.Value ? Convert.ToDateTime(reader["createdAt"]) : default,
                    CreatedBy = reader["createdBy"]?.ToString() ?? string.Empty,
                    LastUpdatedAt = reader["lastUpdatedAt"] != DBNull.Value ? Convert.ToDateTime(reader["lastUpdatedAt"]) : default,
                    LastUpdatedBy = reader["lastUpdatedBy"]?.ToString() ?? string.Empty,
                    IsActive = reader["isActive"] != DBNull.Value && Convert.ToBoolean(reader["isActive"]),
                    IsHidden = reader["isHidden"] != DBNull.Value && Convert.ToBoolean(reader["isHidden"])
                };

            }

            return null;
        }

        public async Task<string?> UpdatePageVersionAsync(string id, string version)
        {
            using var cmd = await _context.CreateStoredProcedureCommandAsync("usp_Pages_UpdateVersionByID");

            cmd.Parameters.AddWithValue("@id", id);
            cmd.Parameters.AddWithValue("@Version", version);

            var updatedPageVersion = new SqlParameter("@updated_page_version", SqlDbType.VarChar, 50)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(updatedPageVersion);

            await cmd.ExecuteNonQueryAsync();
            return updatedPageVersion.Value?.ToString();
        }
    }
}
