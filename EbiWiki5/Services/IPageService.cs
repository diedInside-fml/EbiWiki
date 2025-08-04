using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public interface IPageService
    {
        Task<List<PageNameOnly>> GetPageNames(string topicId);
        Task<bool> HidePage(string pageId);
        Task<bool> DeletePage(string pageId);
        Task<int> HideBulkPage(HashSet<string> itemIds);
    }
}
