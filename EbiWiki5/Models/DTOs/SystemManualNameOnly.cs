using System.ComponentModel.DataAnnotations;

namespace EbiWiki5.Models.DTOs
{
    public class SystemManualNameOnly
    {
        // Lightweight DTOs for name-only queries
        public class SystemNameOnly
        {
            public int SystemID { get; set; }
            public string SystemName { get; set; }
        }

        public class CategoryNameOnly
        {
            public int CategoryID { get; set; }
            public string CategoryName { get; set; }
            [MaxLength(10)]
            public string Description { get; set; }
        }

        public class TopicNameOnly
        {
            public int TopicID { get; set; }
            public string TopicName { get; set; }
            public bool HasChildren { get; set; }
            public bool HasPages { get; set; }
        }

        public class PageNameOnly
        {
            public int PageID { get; set; }
            public string Title { get; set; }
            public string Version { get; set; }
            public bool IsActive { get; set; }
            public DateTime LastUpdatedAt { get; set; }
        }
    }
}
