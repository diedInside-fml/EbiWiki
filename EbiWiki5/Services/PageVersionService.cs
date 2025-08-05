using EbiWiki5.Data;
using EbiWiki5.Models.DTOs.PageVersions;
using Microsoft.Data.SqlClient;
using System.Data;

namespace EbiWiki5.Services
{
    public class PageVersionService : IPageVersionService
    {
        private readonly AppDbContext _context;

        public PageVersionService(AppDbContext context)
        {
            _context = context;
        }
        public async Task<List<PageVersionDTO>> GetPageVersionAllAsync()
        {
            var result = new List<PageVersionDTO>();

            using var cmd = await _context.CreateStoredProcedureCommandAsync("usp_PagesVersion_getall");
            using var reader = await cmd.ExecuteReaderAsync();
            while (await reader.ReadAsync())
            {
                var dto = new PageVersionDTO
                {
                    VersionID = reader["versionID"]?.ToString() ?? string.Empty,
                    PageID = reader["pageID"]?.ToString() ?? string.Empty,
                    Content = reader["content"]?.ToString() ?? string.Empty,
                    Version = reader["version"]?.ToString() ?? string.Empty,
                    CreatedAt = Convert.ToDateTime(reader["createdAt"]),
                    CreatedBy = reader["createdBy"]?.ToString() ?? string.Empty,
                    IsCurrent = Convert.ToBoolean(reader["isCurrent"])
                };

                result.Add(dto);
            }

            return result;
        }

        public async Task<PageVersionDTO?> GetPageVersionByIdAsync(string id)
        {
            using var cmd = await _context.CreateStoredProcedureCommandAsync("usp_PagesVersion_getone");
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            if (await reader.ReadAsync())
            {
                return new PageVersionDTO
                {
                    VersionID = reader["versionID"]?.ToString() ?? string.Empty,
                    PageID = reader["pageID"]?.ToString() ?? string.Empty,
                    Content = reader["content"]?.ToString() ?? string.Empty,
                    Version = reader["version"]?.ToString() ?? string.Empty,
                    CreatedAt = Convert.ToDateTime(reader["createdAt"]),
                    CreatedBy = reader["createdBy"]?.ToString() ?? string.Empty,
                    IsCurrent = Convert.ToBoolean(reader["isCurrent"])
                };
            }

            return null;
        }

        public async Task<List<PageVersionDTO>> GetAllPageVersionsByPageIdAsync(string id)
        {
            using var cmd = await _context.CreateStoredProcedureCommandAsync("usp_PagesVersion_GetByPageID");
            cmd.Parameters.AddWithValue("@id", id);

            using var reader = await cmd.ExecuteReaderAsync();

            var result = new List<PageVersionDTO>();
            while (await reader.ReadAsync())
            {
                result.Add(new PageVersionDTO
                {
                    VersionID = reader["versionID"]?.ToString() ?? string.Empty,
                    PageID = reader["pageID"]?.ToString() ?? string.Empty,
                    Content = reader["content"]?.ToString() ?? string.Empty,
                    Version = reader["version"]?.ToString() ?? string.Empty,
                    CreatedAt = Convert.ToDateTime(reader["createdAt"]),
                    CreatedBy = reader["createdBy"]?.ToString() ?? string.Empty,
                    CreatedByFullName = reader["createdByFullName"]?.ToString() ?? string.Empty,
                    IsCurrent = Convert.ToBoolean(reader["isCurrent"])
                });
            }

            return result;
        }

        public async Task<string?> UpdateEditedPageVersionAsync(PageVersionDTO dto)
        {
            using var cmd = await _context.CreateStoredProcedureCommandAsync("usp_PagesVersion_save");

            cmd.Parameters.AddWithValue("@VersionID", dto.VersionID);
            cmd.Parameters.AddWithValue("@PageID", dto.PageID);
            cmd.Parameters.AddWithValue("@Content", dto.Content);
            cmd.Parameters.AddWithValue("@Version", dto.Version);
            cmd.Parameters.AddWithValue("@CreatedBy", dto.CreatedBy);
            cmd.Parameters.AddWithValue("@IsCurrent", dto.IsCurrent);
            cmd.Parameters.AddWithValue("@new", 0);

            var newIdParam = new SqlParameter("@new_id", SqlDbType.Char, 15)
            {
                Direction = ParameterDirection.Output
            };
            cmd.Parameters.Add(newIdParam);

            await cmd.ExecuteNonQueryAsync();
            return newIdParam.Value?.ToString();
        }
    }
}
