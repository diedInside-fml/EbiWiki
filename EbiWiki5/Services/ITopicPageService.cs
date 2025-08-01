using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public interface ITopicPageService
    {
        Task<List<SystemNameOnly>> GetSystemNames();
        Task<List<CategoryNameOnly>> GetCategoryNames(string systemId);
        Task<List<TopicNameOnly>> GetRootTopicNames(string categoryId);
        Task<List<TopicNameOnly>> GetChildTopicNames(string parentTopicId);
        Task<List<PageNameOnly>> GetPageNames(string topicId);
        Task<bool> HidePage(string pageId);
        Task<bool> DeletePage(string pageId);
        Task<(int, bool)> DeleteTopic(string topicId);
        Task<bool> DeleteCategory(string categoryId);
        Task<bool> DeleteSystemType(string systemId);
        Task<int> HideBulkPage(HashSet<string> itemIds);
        Task<int> DeleteBulkPage(HashSet<string> itemIds);
    }
}
