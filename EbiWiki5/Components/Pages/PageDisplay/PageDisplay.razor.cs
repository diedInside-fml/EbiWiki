using EbiWiki5.Models.DTOs.Pages;
using Microsoft.AspNetCore.Components;
using EbiWiki5.Helper;
using EbiWiki5.Services;

namespace EbiWiki5.Components.Pages.PageDisplay // Ensure namespace matches folder structure
{
    public partial class PageDisplay : ComponentBase
    {
        [Inject] private PageState PageState { get; set; } = default!;
        [Inject] private IPageService PageService { get; set; } = default!;

        private PageDTO? Page;
        private MarkupString RenderedContent;

        protected override async Task OnInitializedAsync()
        {
            var pageId = PageState.LastPageId;
            if (!string.IsNullOrEmpty(pageId))
            {
                Page = await PageService.GetPageByIdAsync(pageId);
                if (Page != null)
                {
                    RenderedContent = new MarkupString(Page.Content);
                }
            }
        }
    }
}
