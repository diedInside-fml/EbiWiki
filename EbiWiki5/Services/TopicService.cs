using EbiWiki5.Data;
using EbiWiki5.Models.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public class TopicService : ITopicService
    {
        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ILogger<TopicService> _logger;

        public TopicService(IDbContextFactory<AppDbContext> contextFactory, ILogger<TopicService> logger)
        {
            _contextFactory = contextFactory;
            _logger = logger;
        }

        public async Task<TopicInformationDTO> GetTopic(string topicId)
        {
            using var context = _contextFactory.CreateDbContext();

            var result = context
                .Database
                .SqlQueryRaw<TopicInformationDTO>(
                "EXEC usp_Topic_getone @id", new SqlParameter("@id", topicId)
                )
                .AsEnumerable()
                .FirstOrDefault();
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

        public async Task<(int, bool)> DeleteTopic(string topicId)
        {
            var rowsAffected = 0;
            using var context = _contextFactory.CreateDbContext();

            //The delete works by deleting all the parentId from all the rows it exist in
            //So that when it is trying to delete no child topic is preventing it from deletion
            //because of the foreign key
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

        public async Task<bool> UpdateTopic(TopicInformationDTO topic)
        {
            using var context = _contextFactory.CreateDbContext();
            var result = await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Topic_UpdateTopic @id, @name, @desc, @updatedBy",
                new SqlParameter("@id", topic.topicID),
                new SqlParameter("@name", topic.topicName),
                new SqlParameter("@desc", topic.topicDescription),
                new SqlParameter("@updatedBy", topic.lastUpdatedBy)
            );

            return result > 0;
        }
    }
}
