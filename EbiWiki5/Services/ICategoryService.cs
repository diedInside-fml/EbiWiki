using EbiWiki5.Models.DTOs;
using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public interface ICategoryService
    {
        Task<CategoryInformationDTO?> GetCategory(string categoryId);
        Task<List<CategoryNameOnly>> GetCategoryNames(string systemId);
        Task<bool> DeleteCategory(string categoryId);
        Task<bool> UpdateCategory(CategoryInformationDTO category);
    }
}
