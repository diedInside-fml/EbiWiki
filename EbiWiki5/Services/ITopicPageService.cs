using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public interface ITopicPageService
    {
        Task<List<SystemNameOnly>> GetSystemNames();
        Task<List<CategoryNameOnly>> GetCategoryNames(int systemId);
        Task<List<TopicNameOnly>> GetRootTopicNames(int categoryId);
        Task<List<TopicNameOnly>> GetChildTopicNames(int parentTopicId);
        Task<List<PageNameOnly>> GetPageNames(int topicId);
        Task<bool> HidePage(int pageId);
        Task<bool> DeletePage(int pageId);
    }
}
