using EbiWiki5.Models.DTOs.PageVersions;

namespace EbiWiki5.Services
{
    public interface IPageVersionService
    {
        Task<List<PageVersionDTO>> GetPageVersionAllAsync();
        Task<PageVersionDTO?> GetPageVersionByIdAsync(string id);
        Task<List<PageVersionDTO>> GetAllPageVersionsByPageIdAsync(string id);
        Task<string?> UpdateEditedPageVersionAsync(PageVersionDTO dto);
    }
}
