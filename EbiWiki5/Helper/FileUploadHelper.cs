using Microsoft.AspNetCore.Components.Forms;

namespace EbiWiki5.Helper
{
    public class FileUploadHelper
    {
        public bool IsValidImageExtension(string fileName)
        {
            var extension = Path.GetExtension(fileName).ToLowerInvariant();
            return new[] { ".jpg", ".jpeg", ".png" }.Contains(extension);
        }

        public bool IsValidFileSize(long size)
        {
            const long maxSize = 2 * 1024 * 1024;
            return size <= maxSize;
        }

        public (string imageName, string imageDescription) SetDefaultImageMetadata(string fileName)
        {
            string name = Path.GetFileNameWithoutExtension(fileName);
            return (name, "");
        }

        public bool IsImageNameValid(string? name, out string sanitized)
        {
            sanitized = new string((name ?? "")
                .Where(c => char.IsLetterOrDigit(c) || c == '-' || c == '_')
                .ToArray());

            return !string.IsNullOrWhiteSpace(sanitized);
        }

        public string GetUniqueFilePath(string baseName, string extension, out string relativePath)
        {
            string resourcesDir = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Resources");
            Directory.CreateDirectory(resourcesDir);

            string fileName = $"{baseName}{extension}";
            string filePath = Path.Combine(resourcesDir, fileName);

            int counter = 1;
            while (System.IO.File.Exists(filePath))
            {
                fileName = $"{baseName} ({counter}){extension}";
                filePath = Path.Combine(resourcesDir, fileName);
                counter++;
            }

            relativePath = Path.Combine("Resources", fileName);
            return filePath;
        }

        public async Task SaveFileAsync(string path, IBrowserFile file)
        {
            await using var stream = new FileStream(path, FileMode.Create);
            await file.OpenReadStream().CopyToAsync(stream);
        }

    }
}
