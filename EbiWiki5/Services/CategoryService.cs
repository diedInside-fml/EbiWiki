using EbiWiki5.Data;
using EbiWiki5.Models.DTOs;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public class CategoryService : ICategoryService
    {

        private readonly IDbContextFactory<AppDbContext> _contextFactory;
        private readonly ILogger<CategoryService> _logger;

        public CategoryService(IDbContextFactory<AppDbContext> contextFactory, ILogger<CategoryService> logger)
        {
            _contextFactory = contextFactory;
            _logger = logger;
        }
        public async Task<bool> DeleteCategory(string categoryId)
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
    }
}
