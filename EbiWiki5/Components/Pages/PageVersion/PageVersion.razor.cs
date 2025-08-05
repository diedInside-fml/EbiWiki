using EbiWiki5.Helper;
using EbiWiki5.Models.DTOs.PageVersions;
using EbiWiki5.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.JSInterop;

namespace EbiWiki5.Components.Pages.PageVersion
{
    public partial class PageVersion : ComponentBase
    {
        [Inject] private IJSRuntime JSRuntime { get; set; } = default!;
        [Inject] private IPageVersionService PageVersionService { get; set; } = default!;
        [Inject] private IPageService PageService { get; set; } = default!;
        [Inject] PageState PageState { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private TempContent TempContent { get; set; } = default!;

        private List<PageVersionDTO> versions = new();

        private string? editingVersionId = null;
        private string editableVersionText = string.Empty;
        private Dictionary<string, List<PageVersionDTO>> groupedVersions = new();
        private PageVersionDTO? selectedVersion;
        private bool showConfirmationDialog = false;

        protected override async Task OnInitializedAsync()
        {
            await LoadAndProcessVersionsAsync();
        }
        private async Task LoadAndProcessVersionsAsync()
        {
            var pageID = PageState.LastPageId;
            Console.WriteLine("PageID from state: " + pageID);

            if (string.IsNullOrEmpty(pageID)) return;

            versions = await PageVersionService.GetAllPageVersionsByPageIdAsync(pageID);
            versions = versions.OrderByDescending(v => v.CreatedAt).ToList();

            var currentPath = Navigation.ToBaseRelativePath(Navigation.Uri);
            currentPath = "/" + currentPath.Split('#')[0];

            foreach (var version in versions)
            {
                version.Content = AnchorLinkHelper.ReplaceAnchorLinks(version.Content, currentPath);
            }

            groupedVersions = versions
                .GroupBy(v =>
                {
                    var date = v.CreatedAt;
                    return date.Year == DateTime.Now.Year
                        ? date.ToString("MMMM")
                        : date.ToString("MMMM yyyy");
                })
                .ToDictionary(g => g.Key, g => g.ToList());

            selectedVersion = versions.FirstOrDefault(v => v.IsCurrent);
        }

        private async Task GoBack()
        {
            await JSRuntime.InvokeVoidAsync("history.back");
        }

        private void OnVersionClick(PageVersionDTO version)
        {
            Console.WriteLine($"Clicked version: {version.Version}");
            selectedVersion = version;
        }
        private void ShowReloadConfirmation()
        {
            if (selectedVersion != null)
            {
                showConfirmationDialog = true;
                StateHasChanged();
            }
        }

        private void HideReloadConfirmation()
        {
            showConfirmationDialog = false;
            StateHasChanged();
        }

        private async Task ConfirmReloadVersion()
        {
            showConfirmationDialog = false;
            StateHasChanged();

            if (selectedVersion != null)
            {
                TempContent.TempContentString = selectedVersion.Content;
                await JSRuntime.InvokeVoidAsync("history.back");
            }
        }

        private void StartEditing(PageVersionDTO version)
        {
            editingVersionId = version.VersionID;
            editableVersionText = version.Version;
        }

        private async Task HandleVersionEditKey(KeyboardEventArgs e, PageVersionDTO version)
        {
            if (e.Key == "Enter")
            {
                await FinalizeVersionEdit(version);
            }
        }

        private async Task FinalizeVersionEdit(PageVersionDTO version)
        {
            // Only update if there's a change
            if (!string.IsNullOrWhiteSpace(editableVersionText) && editableVersionText != version.Version)
            {
                version.Version = editableVersionText;

                await OnVersionUpdated(version);
            }

            // Exit edit mode
            editingVersionId = null;
        }

        private async Task OnVersionUpdated(PageVersionDTO updatedVersion)
        {
            Console.WriteLine($"Updated version ID: {updatedVersion.VersionID}, new value: {updatedVersion.Version}");

            var result = await PageVersionService.UpdateEditedPageVersionAsync(updatedVersion);

            if (!string.IsNullOrEmpty(result))
            {
                Console.WriteLine($"Version update successful. New ID (if any): {result}");
                if (updatedVersion.IsCurrent)
                {
                    var pageVersionEditResult = await PageService.UpdatePageVersionAsync(updatedVersion.PageID, updatedVersion.Version);
                    if (pageVersionEditResult != null)
                    {
                        Console.WriteLine($"Version in Page update successful. Result: {pageVersionEditResult}");
                    }
                    else
                    {
                        Console.WriteLine($"Version in Page update failed.");
                    }
                }
            }
            else
            {
                Console.WriteLine("Version update failed or no new ID returned.");
            }

            var updatedId = updatedVersion.VersionID;

            await LoadAndProcessVersionsAsync();

            selectedVersion = versions.FirstOrDefault(v => v.VersionID == updatedId);
        }

    }
}
