using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public interface ITopicService
    {
        Task<List<TopicNameOnly>> GetRootTopicNames(string categoryId);
        Task<List<TopicNameOnly>> GetChildTopicNames(string parentTopicId);
        Task<(int, bool)> DeleteTopic(string topicId);
    }
}
