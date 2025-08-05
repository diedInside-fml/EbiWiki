using System.Text.RegularExpressions;

namespace EbiWiki5.Helper
{
    public static class AnchorLinkHelper
    {
        public static string ReplaceAnchorLinks(string content, string basePath)
        {
            if (string.IsNullOrEmpty(content) || string.IsNullOrEmpty(basePath))
                return content;

            // Regex to find anchor hrefs like href="pageEditor#anchorName"
            var pattern = @"href\s*=\s*[""'](?:[^""'#]*)#([^""']+)[""']";

            return Regex.Replace(content, pattern, match =>
            {
                var anchorName = match.Groups[1].Value;
                var newHref = $"href=\"{basePath}#{anchorName}\"";
                return newHref;
            }, RegexOptions.IgnoreCase);
        }
    }
}
