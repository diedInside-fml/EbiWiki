using EbiWiki5.Models.DTOs;
using static EbiWiki5.Models.DTOs.SystemManualNameOnly;

namespace EbiWiki5.Services
{
    public interface ITopicPageService
    {
        Task<List<SystemNameOnly>> GetSystemNames();
        Task<int> DeleteBulkPage(HashSet<string> itemIds);
        Task<bool> DeleteSystemType(string systemId);
    }
}
