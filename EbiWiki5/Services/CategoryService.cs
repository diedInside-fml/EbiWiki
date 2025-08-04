using EbiWiki5.Data;
using EbiWiki5.Models.DTOs;
using EbiWiki5.Models.Entities;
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

        // With parameters (safer)
        public async Task<CategoryInformationDTO> GetCategory(string categoryId)
        {
            using var context = _contextFactory.CreateDbContext();

            var result = context
                .Database
                .SqlQueryRaw<CategoryInformationDTO>(
                    "EXEC usp_Category_getCategoryAllFields @id",
                    new SqlParameter("@id", categoryId)
                )
                .AsEnumerable()
                .FirstOrDefault();
            return result;
        }

        public async Task<bool> UpdateCategory(CategoryInformationDTO category)
        {
            using var context = _contextFactory.CreateDbContext();

            var result = await context.Database.ExecuteSqlRawAsync(
                "EXEC usp_Category_updateCategory @p0, @p1, @p2, @p3",
                category.categoryID,
                category.categoryName,
                category.categoryDescription,
                category.lastUpdatedBy
            );

            return result > 0;
        }

        // Load all category names for a system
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
    }
}
