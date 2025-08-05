using Microsoft.AspNetCore.Components.Forms;

namespace EbiWiki5.Services
{
    public class TempImageService
    {
        private static readonly List<string> _tempFiles = new();
        private readonly string _tempDir;
        private readonly string _resourcesDir;

        public TempImageService()
        {
            _tempDir = Path.Combine(Environment.CurrentDirectory, "wwwroot", "TempImages");
            _resourcesDir = Path.Combine(Environment.CurrentDirectory, "wwwroot", "Resources");

            Directory.CreateDirectory(_tempDir);
            Directory.CreateDirectory(_resourcesDir);
        }

        public List<string> getAllTempFile()
        {
            return _tempFiles;
        }

        public string GetTempFilePath(string baseName, string extension, out string relativePath)
        {
            // Clean the base name first (remove any existing numbering)
            baseName = GetBaseFileName(baseName + extension); // Add extension temporarily for extraction

            string fileName = $"{baseName}{extension}";
            string fullPath = Path.Combine(_tempDir, fileName);
            int counter = 1;

            while (File.Exists(fullPath))
            {
                fileName = $"{baseName} ({counter}){extension}";
                fullPath = Path.Combine(_tempDir, fileName);
                counter++;
            }

            relativePath = Path.Combine("TempImages", fileName);
            _tempFiles.Add(fullPath);
            return fullPath;
        }

        public async Task SaveTempFileAsync(string path, IBrowserFile file)
        {
            await using var stream = new FileStream(path, FileMode.Create);
            await file.OpenReadStream().CopyToAsync(stream);
        }

        public void CleanupAll()
        {
            foreach (var file in _tempFiles)
            {
                try
                {
                    if (File.Exists(file))
                        File.Delete(file);
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Error deleting: " + ex.Message);
                }
            }

            _tempFiles.Clear();
        }

        public Dictionary<string, string> CommitAllToResourcesWithMapping()
        {
            var pathMappings = new Dictionary<string, string>();
            foreach (var tempFile in _tempFiles)
            {
                string originalFileName = Path.GetFileName(tempFile);

                // Extract the base name without any existing numbering
                string baseName = GetBaseFileName(originalFileName);
                string extension = Path.GetExtension(originalFileName);

                // Find a unique name in the Resources directory
                string fileName = $"{baseName}{extension}";
                string newPath = Path.Combine(_resourcesDir, fileName);
                int count = 1;

                while (File.Exists(newPath))
                {
                    fileName = $"{baseName} ({count}){extension}";
                    newPath = Path.Combine(_resourcesDir, fileName);
                    count++;
                }

                File.Move(tempFile, newPath);

                // Map the old temp path to new resources path
                string oldRelativePath = $"/TempImages/{originalFileName}";
                string newRelativePath = $"/Resources/{fileName}";
                pathMappings[oldRelativePath] = newRelativePath;
            }
            _tempFiles.Clear();
            return pathMappings;
        }

        private string GetBaseFileName(string fileName)
        {
            string nameWithoutExt = Path.GetFileNameWithoutExtension(fileName);

            // Remove any existing numbering pattern like " (1)", " (2)", etc.
            var regex = new System.Text.RegularExpressions.Regex(@" \(\d+\)$");
            while (regex.IsMatch(nameWithoutExt))
            {
                nameWithoutExt = regex.Replace(nameWithoutExt, "");
            }

            return nameWithoutExt;
        }

    }



}
