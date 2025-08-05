window.setQuillEditorMinHeight = () => {
    const editor = document.querySelector('.ql-editor');
    if (editor) {
        editor.style.minHeight = '200px';
        editor.style.lineHeight = '1.42';
    }
}

window.logToConsole = function (message) {
    console.error("From C#: ", message);
};

window.pageEditorInterop = {
    setPageEditorRef: function (dotNetRef) {
        window.pageEditorRef = dotNetRef;
    },

    enableUnloadWarning: function () {
        window.onbeforeunload = function (e) {
            e.preventDefault();
            e.returnValue = '';
            return '';
        };
    },

    setEditorChangeHandler: function () {
        const tryBindEditor = () => {
            const editor = document.querySelector('.ql-editor');
            if (editor) {
                editor.addEventListener('input', () => {
                    if (window.pageEditorRef) {
                        window.pageEditorRef.invokeMethodAsync('NotifyEditorDirty');
                    }
                });
            } else {
                setTimeout(tryBindEditor, 300);
            }
        };
        tryBindEditor();
    },

    disableUnloadWarning: function () {
        window.onbeforeunload = null;
    },

    triggerEditorDirty: function () {
        if (window.pageEditorRef) {
            window.pageEditorRef.invokeMethodAsync('NotifyEditorDirty');
            console.log("interop editor dirty triggered");

            // Simulate user input by dispatching an input event
            const editor = document.querySelector('.ql-editor');
            if (editor) {
                const event = new Event('input', { bubbles: true });
                editor.innerHTML += ' ';
                editor.dispatchEvent(event);

            }
        }
    }

};

window.triggerFileInputClick = (id) => {
    document.getElementById(id).click();
};

// Global variable to store cursor position
let capturedCursorPosition = null;

// Capture cursor position before image upload
window.captureCursorPosition = () => {
    console.log("Capturing cursor position...");

    const quillEditor = document.querySelector(".ql-editor");
    if (!quillEditor) {
        console.error("Quill editor not found for cursor capture");
        return false;
    }

    // Get the Quill instance
    let quill = null;
    let parent = quillEditor.parentElement;

    while (parent && !quill) {
        if (parent.__quill) {
            quill = parent.__quill;
            break;
        }
        parent = parent.parentElement;
    }

    if (!quill) {
        console.error("Quill instance not found for cursor capture");
        return false;
    }

    try {
        // Get current cursor position
        const range = quill.getSelection();
        console.log("Captured selection range:", range);

        if (range && range.index !== undefined) {
            capturedCursorPosition = range.index;
            console.log("Captured cursor position:", capturedCursorPosition);
            return true;
        } else {
            // If no selection, try to get the end position
            const length = quill.getLength();
            capturedCursorPosition = length - 1;
            console.log(
                "No selection found, using end position:",
                capturedCursorPosition
            );
            return true;
        }
    } catch (error) {
        console.error("Error capturing cursor position:", error);
        capturedCursorPosition = null;
        return false;
    }
};

// Preserve cursor position when dialog opens
window.preserveCursorPosition = () => {
    console.log("Preserving cursor position for dialog...");

    // If we don't have a captured position yet, capture it now
    if (capturedCursorPosition === null) {
        captureCursorPosition();
    }

    console.log("Cursor position preserved:", capturedCursorPosition);
};

// Clear cursor position when not needed
window.clearCursorPosition = () => {
    capturedCursorPosition = null;
    console.log("Cursor position cleared");
};

// Insert image at captured cursor position
window.insertImageAtCursor = (imageUrl, altText, title) => {
    console.log("Inserting image at cursor position...");

    const quillEditor = document.querySelector(".ql-editor");
    if (!quillEditor) {
        console.error("Quill editor not found");
        return false;
    }

    // Get the Quill instance
    let quill = null;
    let parent = quillEditor.parentElement;

    while (parent && !quill) {
        if (parent.__quill) {
            quill = parent.__quill;
            break;
        }
        parent = parent.parentElement;
    }

    if (!quill) {
        console.error("Quill instance not found");
        return false;
    }

    try {
        let insertPosition = 0;

        // Use captured cursor position if available
        if (capturedCursorPosition !== null) {
            insertPosition = capturedCursorPosition;
            console.log("Using captured cursor position:", insertPosition);
        } else {
            // Fallback: insert at the end
            const length = quill.getLength();
            insertPosition = length - 1;
            console.log("No captured position, inserting at end:", insertPosition);
        }

        // Insert the image at the determined position
        console.log("Inserting image at position:", insertPosition);
        quill.insertEmbed(insertPosition, "image", imageUrl);

        // Set cursor position after the image
        quill.setSelection(insertPosition + 1, 0);

        // Clear captured position
        capturedCursorPosition = null;

        console.log("Image inserted successfully");
        return true;
    } catch (error) {
        console.error("Error inserting image:", error);
        return false;
    }
};

window.initCustomLinkSanitizer = () => {
    const Quill = window.Quill;
    if (!Quill) return;

    const Link = Quill.import('formats/link');

    Link.sanitize = function (url) {
        if (!url) return null;

        try {
            // Ensure proper scheme
            if (!/^https?:\/\//i.test(url)) {
                url = 'https://' + url;
            }

            // Validate URL
            const parsed = new URL(url);
            return parsed.href;
        } catch (e) {
            return null;
        }
    };
};

window.getQuillSelectedTextForAnchorLink = function () {
    const editor = document.querySelector('.ql-editor');
    const selection = window.getSelection();

    if (!editor || !selection || selection.rangeCount === 0) {
        return "";
    }

    const range = selection.getRangeAt(0);
    if (!range || range.collapsed) {
        return "";
    }

    // Check if selection is inside the Quill editor
    if (!editor.contains(range.commonAncestorContainer)) {
        return "";
    }

    return selection.toString();
};

window.getQuillHeaders = function () {
    const editor = document.querySelector('.ql-editor');
    if (!editor) return [];

    const headers = editor.querySelectorAll("h1, h2, h3, h4, h5");
    const headerList = [];

    headers.forEach(header => {
        const text = header.innerText || header.textContent || "";
        if (text.trim().length > 0) {
            headerList.push(text.trim());
        }
    });

    return headerList;
};

document.addEventListener('click', function (e) {
    if (e.target.tagName === 'A' && e.target.href.includes('#')) {
        e.target.setAttribute('target', '_self');
    }
});

window.insertAnchorLink = function (headerText, anchorText) {
    if (!window._customLinkRegistered) {
        const Link = Quill.import('formats/link');
        const BaseLinkFormat = Object.getPrototypeOf(Link.prototype);

        Link.sanitize = (url) => url;

        Link.prototype.format = function (name, value) {
            if (name === 'link' && value) {
                this.domNode.setAttribute('href', value);
                this.domNode.setAttribute('target', '_self');
            } else {
                BaseLinkFormat.format.call(this, name, value);
            }
        };

        Quill.register(Link, true);
        window._customLinkRegistered = true;
    }

    const editor = document.querySelector('.ql-editor');
    if (!editor) return;

    const slugify = (str) =>
        str.trim().toLowerCase().replace(/\s+/g, '-').replace(/[^\w\-]/g, '');

    const baseId = slugify(headerText);
    let uniqueId = baseId;
    let count = 1;

    while (document.getElementById(uniqueId)) {
        uniqueId = `${baseId}-${count++}`;
    }

    const headers = editor.querySelectorAll('h1, h2, h3, h4, h5');
    for (let header of headers) {
        if (header.innerText.trim() === headerText.trim()) {
            header.id = uniqueId;
            break;
        }
    }

    const selection = window.getSelection();
    if (!selection || selection.rangeCount === 0 || selection.isCollapsed) return;

    const range = selection.getRangeAt(0);
    const link = document.createElement('a');
    link.href = `${window.location.pathname}#${uniqueId}`;
    link.textContent = anchorText || range.toString();
    link.setAttribute('target', '_self');

    range.deleteContents();
    range.insertNode(link);
};
