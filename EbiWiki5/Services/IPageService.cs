using static EbiWiki5.Models.DTOs.SystemManualNameOnly;
using EbiWiki5.Models.DTOs.Pages;

namespace EbiWiki5.Services
{
    public interface IPageService
    {
        Task<List<PageNameOnly>> GetPageNames(string topicId);
        Task<bool> HidePage(string pageId);
        Task<bool> DeletePage(string pageId);
        Task<int> HideBulkPage(HashSet<string> itemIds);

        // here
        Task<string?> SaveNewPageAsync(CreateNewPageDTO dto);
        Task<string?> UpdateEditedPageAsync(EditPageDTO dto);
        Task<PageDTO?> GetPageByIdAsync(string id);
        Task<string?> UpdatePageVersionAsync(string id, string version);

        // until here
    }
}
