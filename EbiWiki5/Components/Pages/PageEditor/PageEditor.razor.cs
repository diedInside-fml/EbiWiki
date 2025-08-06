using Blazored.TextEditor;
using EbiWiki5.Helper;
using EbiWiki5.Models.DTOs.Pages;
using EbiWiki5.Services;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Forms;
using Microsoft.AspNetCore.Components.Routing;
using Microsoft.JSInterop;
using System.Text.Encodings.Web;

namespace EbiWiki5.Components.Pages.PageEditor
{
    public partial class PageEditor : ComponentBase, IDisposable
    {
        [Inject] private IJSRuntime JS { get; set; } = default!;
        [Inject] private IPageService PageService { get; set; } = default!;
        [Inject] private PageState PageState { get; set; } = default!;
        [Inject] private TempContent TempContent { get; set; } = default!;
        [Inject] private NavigationManager Navigation { get; set; } = default!;
        [Inject] private TempImageService TempImageService { get; set; } = default!;

        // UI References
        public InputFile inputFile = null!;
        public BlazoredTextEditor QuillHtml = null!;
        private FileUploadHelper _fileHelper = new();

        // State variables
        public string QuillHTMLContent = string.Empty;
        public IBrowserFile? selectedFile;
        public bool showImageDialog = false;
        public string imageName = string.Empty;
        public string imageDescription = string.Empty;
        public string? imageDataUrl = string.Empty;
        private bool _isPublishedOrEdited = false;

        public bool showAnchorDialog = false;
        public string anchorText = string.Empty;
        public string selectedAnchor = string.Empty;
        public List<string>? anchorHeaders;
        private bool isEditorDirty = false;
        private DotNetObjectReference<PageEditor>? objRef;


        // Page mode variables
        public string PageMode { get; set; } = "addNew"; // Default to addNew
        public bool IsAddNewMode => PageMode == "addNew";
        public bool IsEditMode => PageMode == "edit";

        protected override async Task OnInitializedAsync()
        {
            if (!string.IsNullOrEmpty(PageState.PageAction))
            {
                PageMode = PageState.PageAction;
            }

            await base.OnInitializedAsync();
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            if (firstRender)
            {
                objRef = DotNetObjectReference.Create(this);

                await JS.InvokeVoidAsync("pageEditorInterop.setPageEditorRef", objRef); // Fix: Pass objRef instead of assembly name

                await JS.InvokeVoidAsync("setQuillEditorMinHeight");
                await JS.InvokeVoidAsync("initCustomLinkSanitizer");

                Navigation.RegisterLocationChangingHandler(HandleLocationChanging);

                await JS.InvokeVoidAsync("pageEditorInterop.enableUnloadWarning");

                await JS.InvokeVoidAsync("pageEditorInterop.setEditorChangeHandler");

                await LoadTextEditorContent();
            }
        }

        private async Task LoadTextEditorContent()
        {
            if (PageMode == "edit")
            {
                var tempDto = await PageService.GetPageByIdAsync(PageState.LastPageId ?? string.Empty);
                if (tempDto == null)
                {
                    // Handle the case where the page does not exist — maybe throw, log, or use defaults
                    throw new InvalidOperationException("Page data not found.");
                }

                await loadHtmlWithAnchorLinkHelper(tempDto.Content);
            }

            if (!string.IsNullOrEmpty(TempContent.TempContentString))
            {
                await loadHtmlWithAnchorLinkHelper(TempContent.TempContentString);
                TempContent.TempContentString = string.Empty;

                await Task.Delay(100);
                isEditorDirty = true;
                _isPublishedOrEdited = false;
                await JS.InvokeVoidAsync("pageEditorInterop.triggerEditorDirty");
            }
        }

        private async Task loadHtmlWithAnchorLinkHelper(string content)
        {
            var currentPath = Navigation.ToBaseRelativePath(Navigation.Uri);
            currentPath = "/" + currentPath.Split('#')[0];

            content = AnchorLinkHelper.ReplaceAnchorLinks(content, currentPath);

            await QuillHtml.LoadHTMLContent(content);
        }

        [JSInvokable]
        public Task NotifyEditorDirty()
        {
            isEditorDirty = true;
            StateHasChanged();
            return Task.CompletedTask;
        }

        private async ValueTask HandleLocationChanging(LocationChangingContext context)
        {
            if (isEditorDirty && !_isPublishedOrEdited)
            {
                string msg = "You have unsaved changes. Leave and discard all changes including uploaded images?\n";

                bool confirmed = await JS.InvokeAsync<bool>("confirm", msg);
                if (!confirmed)
                {
                    context.PreventNavigation();
                    return;
                }

                // Clean up state when user confirms navigation
                isEditorDirty = false;
                _isPublishedOrEdited = true;

                // Disable the warning after confirmation
                await JS.InvokeVoidAsync("pageEditorInterop.disableUnloadWarning");
            }
        }

        public void Dispose()
        {
            // Make sure to disable warning when disposing
            _ = JS.InvokeVoidAsync("pageEditorInterop.disableUnloadWarning");


            if (TempContent.TempContentString == string.Empty)
            {
                TempImageService.CleanupAll();
            }

            objRef?.Dispose();
        }

        // Methods for HTML operations
        public async Task GetHTML()
        {
            QuillHTMLContent = await QuillHtml.GetHTML();
            var encodedHtml = HtmlEncoder.Default.Encode(QuillHTMLContent);
            QuillHTMLContent = encodedHtml;
        }

        // Image upload methods
        public async void TriggerImageUpload()
        {
            // Capture cursor position before opening file dialog
            await JS.InvokeVoidAsync("captureCursorPosition");
            await JS.InvokeVoidAsync("triggerFileInputClick", "hiddenFileInput");
        }

        public async Task OnImageSelected(InputFileChangeEventArgs e)
        {
            selectedFile = e.File;

            if (selectedFile == null)
            {
                await JS.InvokeVoidAsync("alert", "No file was selected.");
                return;
            }

            if (!_fileHelper.IsValidImageExtension(selectedFile.Name))
            {
                await JS.InvokeVoidAsync("alert", "Invalid file type. Only JPG, JPEG, and PNG are allowed.");
                return;
            }

            if (!_fileHelper.IsValidFileSize(selectedFile.Size))
            {
                await JS.InvokeVoidAsync("alert", "File size exceeds the 2MB limit.");
                return;
            }

            var (name, desc) = _fileHelper.SetDefaultImageMetadata(selectedFile.Name);
            imageName = name;
            imageDescription = desc;

            await JS.InvokeVoidAsync("preserveCursorPosition");
            showImageDialog = true;
            StateHasChanged();
        }

        public async Task InsertImage()
        {
            if (!_fileHelper.IsImageNameValid(imageName, out string safeImageName))
            {
                await JS.InvokeVoidAsync("alert", "Image name must contain valid characters (letters, numbers, -, _).");
                return;
            }

            string extension = Path.GetExtension(selectedFile!.Name);
            string tempFilePath = TempImageService.GetTempFilePath(safeImageName, extension, out string relativePath);

            try
            {
                await TempImageService.SaveTempFileAsync(tempFilePath, selectedFile);
            }
            catch (Exception ex)
            {
                await JS.InvokeVoidAsync("alert", $"Failed to save image: {ex.Message}");
                return;
            }
            imageDataUrl = $"/{relativePath.Replace("\\", "/")}";
            showImageDialog = false;

            bool success = await JS.InvokeAsync<bool>("insertImageAtCursor", imageDataUrl, imageDescription, safeImageName);

            if (!success)
            {
                string htmlImg = $"<img src='{imageDataUrl}' alt='{imageDescription}' title='{safeImageName}' style='max-width:100%;' />";
                var currentHtml = await QuillHtml.GetHTML();
                await QuillHtml.LoadHTMLContent(currentHtml + htmlImg);
            }
        }

        public void CancelInsert()
        {
            showImageDialog = false;
            selectedFile = null;
            imageDataUrl = null;
        }

        public async Task TriggerAnchorSettingAsync()
        {
            string selectedText = await JS.InvokeAsync<string>("getQuillSelectedTextForAnchorLink");

            if (string.IsNullOrWhiteSpace(selectedText))
            {
                await JS.InvokeVoidAsync("alert", "Please highlight some text in the editor to create an anchor link.");
                showAnchorDialog = false;
            }
            else
            {
                anchorText = selectedText.Trim();

                // Get headers from the editor (returns List<string>)
                anchorHeaders = await JS.InvokeAsync<List<string>>("getQuillHeaders");

                // Optional: if headers are empty, still show dialog since error already shown in UI
                showAnchorDialog = true;
                StateHasChanged();
            }
        }

        public async Task InsertAnchorLinkAsync(string selectedHeader)
        {
            showAnchorDialog = false;

            if (!string.IsNullOrWhiteSpace(selectedHeader) && !string.IsNullOrWhiteSpace(anchorText))
            {
                await JS.InvokeVoidAsync("insertAnchorLink", selectedHeader, anchorText);
            }
        }

        public void CancelAnchor()
        {
            showAnchorDialog = false;
            anchorText = string.Empty;
            selectedAnchor = string.Empty;
            StateHasChanged();
        }

        private async Task<string> GetUpdatedHtmlWithCommittedImagesAsync()
        {
            var pathMappings = TempImageService.CommitAllToResourcesWithMapping();
            var htmlContent = await QuillHtml.GetHTML();

            Console.WriteLine($"Original HTML content: {htmlContent}");

            foreach (var mapping in pathMappings)
            {
                Console.WriteLine($"Replacing {mapping.Key} with {mapping.Value}");
                htmlContent = htmlContent.Replace(mapping.Key, mapping.Value);
            }

            Console.WriteLine($"Final HTML content: {htmlContent}");
            return htmlContent;
        }

        private async Task PrepareEditorForSaveAsync()
        {
            isEditorDirty = false;
            await JS.InvokeVoidAsync("pageEditorInterop.disableUnloadWarning");
        }

        private void HandlePostSave(string newPageId)
        {
            PageState.LastPageId = newPageId;
            _isPublishedOrEdited = true;
            TempImageService.CleanupAll();
            Navigation.NavigateTo("/pageDisplay");
        }

        public async Task OnPublishClick()
        {
            await PrepareEditorForSaveAsync();
            var htmlContent = await GetUpdatedHtmlWithCommittedImagesAsync();

            var dto = new CreateNewPageDTO
            {
                // here
                TopicID = "TPC00000000001",
                Content = htmlContent,
                CreatedBy = "USR00000000001",
            };

            try
            {
                string? newPageId = await PageService.SaveNewPageAsync(dto);

                if (string.IsNullOrEmpty(newPageId))
                    throw new Exception("Page update returned a null or empty ID.");

                HandlePostSave(newPageId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving page: {ex.Message}");
            }
        }

        public async Task OnEditClick()
        {
            await PrepareEditorForSaveAsync();
            var htmlContent = await GetUpdatedHtmlWithCommittedImagesAsync();

            // Make sure this method is async
            var tempDto = await PageService.GetPageByIdAsync(PageState.LastPageId ?? string.Empty);
            if (tempDto == null)
            {
                // Handle the case where the page does not exist — maybe throw, log, or use defaults
                throw new InvalidOperationException("Page data not found.");
            }

            var dto = new EditPageDTO
            {
                PageID = tempDto.PageID,
                TopicID = tempDto.TopicID,
                Content = htmlContent,
                //here
                LastUpdateBy = "USR00000000001",
                isActive = tempDto.IsActive,
                isHidden = tempDto.IsHidden
            };

            try
            {
                string? newPageId = await PageService.UpdateEditedPageAsync(dto);

                if (string.IsNullOrEmpty(newPageId))
                    throw new Exception("Page update returned a null or empty ID.");

                HandlePostSave(newPageId);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error saving page: {ex.Message}");
            }
        }

        public async Task OnPageVersionClick()
        {
            var htmlContent = await QuillHtml.GetHTML();
            TempContent.TempContentString = htmlContent;

            // Temporarily disable warning for intentional navigation
            _isPublishedOrEdited = true;
            await JS.InvokeVoidAsync("pageEditorInterop.disableUnloadWarning");

            Navigation.NavigateTo("/pageVersion");
        }

    }

}
