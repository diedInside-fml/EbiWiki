using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public interface ICategoryService
    {
        Task<List<CategoryNameOnly>> GetCategoryNames(string systemId);
        Task<bool> DeleteCategory(string categoryId);
    }
}
