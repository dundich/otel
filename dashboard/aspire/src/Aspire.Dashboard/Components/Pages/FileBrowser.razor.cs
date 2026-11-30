using System.Globalization;
using System.IO.Enumeration;
using System.Text;
using Aspire.Dashboard.Components.Files;
using Aspire.Dashboard.Components.Content;
using Aspire.Dashboard.Model;
using Aspire.Dashboard.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.Extensions.Localization;
using Microsoft.FluentUI.AspNetCore.Components;
using Icons = Microsoft.FluentUI.AspNetCore.Components.Icons;

namespace Aspire.Dashboard.Components.Pages;

public partial class FileBrowser : ComponentBase
{
    private static readonly HashSet<string> s_textExtensions = new(StringComparer.OrdinalIgnoreCase)
    {
        ".txt", ".log", ".json", ".xml", ".md", ".csv", ".yml", ".yaml",
        ".cs", ".js", ".ts", ".css", ".html", ".razor", ".props", ".targets",
        ".slnx", ".sh", ".ps1", ".env", ".config", ".ini"
    };

    private FileBrowserRoot? _root;
    private FileBrowserRoot? _selectedRoot;
    private string _relativePath = string.Empty;
    private string _mask = "*";
    private string _appliedMask = "*";
    private List<FileEntry> _entries = [];
    private PreviewState? _preview;
    private FileEntry? _loadingEntry;
    private bool _previewLoading;
    private int _previewVersion;
    private string? _error;

    [Parameter]
    public string? Slug { get; set; }

    [Parameter]
    public string? RelativePath { get; set; }

    [Inject]
    public required FileBrowserRootService Tabs { get; init; }

    [Inject]
    public required NavigationManager NavigationManager { get; init; }

    [Inject]
    public required IStringLocalizer<RaMonitorStrings> Loc { get; init; }

    private string Title => Tabs.Title;

    private IReadOnlyList<FileBrowserRoot> Roots => Tabs.Roots;

    private bool IsRoot => string.IsNullOrEmpty(_relativePath);

    private string CurrentPath => IsRoot ? "/" : $"/{_relativePath}";

    private FileEntry? PreviewEntry => _preview?.Entry ?? _loadingEntry;

    private bool ShowPreview => _preview is not null || _previewLoading;

    protected override async Task OnParametersSetAsync()
    {
        await ReloadAsync();
    }

    private async Task ReloadAsync()
    {
        _previewVersion++;
        _preview = null;
        _previewLoading = false;
        _loadingEntry = null;
        _error = null;

        if (string.IsNullOrEmpty(Slug))
        {
            // /files without a root opens the first configured root.
            var first = Tabs.Roots.FirstOrDefault();
            if (first is null)
            {
                _root = null;
                _selectedRoot = null;
                _entries = [];
                _error = Loc["FilesNotConfigured"];
                return;
            }

            NavigationManager.NavigateTo(first.Url, replace: true);
            return;
        }

        var root = Tabs.GetBySlug(Slug);
        if (root is null)
        {
            _root = null;
            _selectedRoot = null;
            _entries = [];
            _error = Loc["FilesRootNotConfigured", Slug];
            return;
        }

        _root = root;
        _selectedRoot = root;
        _relativePath = NormalizeRelativePath(RelativePath);
        await LoadEntriesAsync();
    }

    private async Task LoadEntriesAsync()
    {
        _error = null;
        _entries = [];

        if (_root is null)
        {
            return;
        }

        var fullPath = FileBrowserPath.Resolve(_root.RootPath, _relativePath);
        if (fullPath is null)
        {
            _error = Loc["FilesPathOutsideRoot"];
            return;
        }

        if (!Directory.Exists(fullPath))
        {
            _error = Loc["FilesDirectoryNotFound", fullPath];
            return;
        }

        var masks = ParseMasks(_appliedMask);
        var directory = new DirectoryInfo(fullPath);

        try
        {
            var directories = directory.GetDirectories()
                .Where(d => Matches(d.Name, masks))
                .OrderBy(d => d.Name, StringComparer.OrdinalIgnoreCase)
                .Select(d => CreateEntry(d.Name, GetRelativePath(d.Name), true, 0, d.LastWriteTimeUtc, Loc["FilesFolder"]));

            var files = directory.GetFiles()
                .Where(f => Matches(f.Name, masks))
                .OrderBy(f => f.Name, StringComparer.OrdinalIgnoreCase)
                .Select(f => CreateEntry(f.Name, GetRelativePath(f.Name), false, f.Length, f.LastWriteTimeUtc, GetFileType(f.Name)));

            _entries = directories.Concat(files).ToList();
        }
        catch (Exception ex) when (ex is UnauthorizedAccessException or IOException)
        {
            _error = ex.Message;
        }

        await Task.CompletedTask;
    }

    private string GetRelativePath(string name) =>
        string.IsNullOrEmpty(_relativePath) ? name : $"{_relativePath}/{name}";

    private static FileEntry CreateEntry(string name, string relativePath, bool isDirectory, long size, DateTime lastWriteTimeUtc, string type) =>
        new(name, relativePath, isDirectory, size, new DateTimeOffset(lastWriteTimeUtc, TimeSpan.Zero), type);

    private static string GetFileType(string name)
    {
        var extension = System.IO.Path.GetExtension(name).TrimStart('.');
        return string.IsNullOrEmpty(extension) ? "File" : extension.ToUpperInvariant();
    }

    private static string NormalizeRelativePath(string? path)
    {
        if (string.IsNullOrWhiteSpace(path))
        {
            return string.Empty;
        }

        var normalized = path.Replace('\\', '/').Trim('/');
        return normalized;
    }

    private static string[] ParseMasks(string value)
    {
        var masks = value.Split([';', ','], StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
        return masks.Length == 0 ? ["*"] : masks;
    }

    private static bool Matches(string name, string[] masks) =>
        masks.Any(mask => FileSystemName.MatchesSimpleExpression(mask, name, ignoreCase: true));

    private string DownloadUrl(FileEntry entry) =>
        $"/files/download?root={Uri.EscapeDataString(_root!.Id)}&path={Uri.EscapeDataString(entry.RelativePath)}";

    private void Navigate(FileBrowserRoot root, string relativePath)
    {
        _preview = null;

        var url = root.Url;
        if (!string.IsNullOrWhiteSpace(relativePath))
        {
            var segments = relativePath
                .Split('/', StringSplitOptions.RemoveEmptyEntries)
                .Select(Uri.EscapeDataString);
            url = $"{root.Url}/{string.Join('/', segments)}";
        }

        NavigationManager.NavigateTo(url);
    }

    private void OnRootChanged()
    {
        if (_selectedRoot is { } root)
        {
            Navigate(root, string.Empty);
        }
    }

    private void OpenEntry(FileEntry entry)
    {
        if (entry.IsDirectory && _root is { } root)
        {
            Navigate(root, entry.RelativePath);
        }
    }

    private void GoRoot()
    {
        if (_root is { } root)
        {
            Navigate(root, string.Empty);
        }
    }

    private void GoUp()
    {
        if (IsRoot || _root is not { } root)
        {
            return;
        }

        var index = _relativePath.LastIndexOf('/');
        Navigate(root, index < 0 ? string.Empty : _relativePath[..index]);
    }

    private void SetMask(string? value)
        => _mask = value ?? string.Empty;

    private void ApplyMask()
    {
        _appliedMask = string.IsNullOrWhiteSpace(_mask) ? "*" : _mask.Trim();
        _ = LoadEntriesAsync();
    }

    private void ClearMask()
    {
        _mask = "*";
        _appliedMask = "*";
        _ = LoadEntriesAsync();
    }

    private void OnMaskKeyDown(KeyboardEventArgs args)
    {
        if (args.Key == "Enter")
        {
            ApplyMask();
        }
    }

    private void OnKeyDown(KeyboardEventArgs args)
    {
        if (args.Key == "Home")
        {
            GoRoot();
        }
    }

    private async Task PreviewAsync(FileEntry entry)
    {
        _preview = null;
        _error = null;

        if (_root is null)
        {
            return;
        }

        var fullPath = FileBrowserPath.Resolve(_root.RootPath, entry.RelativePath);
        if (fullPath is null || !File.Exists(fullPath))
        {
            _error = Loc["FilesFileNotFound"];
            return;
        }

        if (!IsPreviewable(entry))
        {
            _error = Loc["FilesPreviewTextOnly"];
            return;
        }

        var version = ++_previewVersion;
        _loadingEntry = entry;
        _previewLoading = true;
        StateHasChanged();

        // Give the renderer a chance to paint the spinner before the file
        // read starts, even for small files that load almost instantly.
        await Task.Yield();

        try
        {
            var bytes = await File.ReadAllBytesAsync(fullPath);
            if (version != _previewVersion)
            {
                return;
            }

            if (bytes.AsSpan().IndexOf((byte)0) >= 0)
            {
                _error = Loc["FilesBinary"];
                return;
            }

            var text = new UTF8Encoding(encoderShouldEmitUTF8Identifier: false, throwOnInvalidBytes: true).GetString(bytes);
            _preview = new PreviewState(entry, new DashboardContent(text, GetContentType(entry)));
            _error = null;
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or DecoderFallbackException)
        {
            if (version != _previewVersion)
            {
                return;
            }

            _error = ex is DecoderFallbackException
                ? Loc["FilesInvalidUtf8"]
                : ex.Message;
        }
        finally
        {
            if (version == _previewVersion)
            {
                _previewLoading = false;
                _loadingEntry = null;
            }
        }
    }

    private void ClosePreview()
    {
        _previewVersion++;
        _preview = null;
        _previewLoading = false;
        _loadingEntry = null;
    }

    private static string GetContentType(FileEntry entry) =>
        System.IO.Path.GetExtension(entry.Name).ToLowerInvariant() switch
        {
            ".md" => DashboardContentTypes.Markdown,
            ".json" => DashboardContentTypes.Json,
            ".yaml" or ".yml" => "yaml",
            _ => DashboardContentTypes.Text
        };

    private static bool IsPreviewable(FileEntry entry) =>
        !entry.IsDirectory &&
        entry.Size <= 5 * 1024 * 1024 &&
        s_textExtensions.Contains(System.IO.Path.GetExtension(entry.Name));

    private static string FormatSize(long bytes)
    {
        string[] units = ["B", "KB", "MB", "GB", "TB"];
        double value = bytes;
        var unit = 0;
        while (value >= 1024 && unit < units.Length - 1)
        {
            value /= 1024;
            unit++;
        }

        return unit == 0
            ? $"{bytes} B"
            : $"{value.ToString("0.#", CultureInfo.InvariantCulture)} {units[unit]}";
    }

    private static Icon GetIcon(FileEntry entry)
    {
        if (entry.IsDirectory)
        {
            return new Icons.Regular.Size16.FolderOpen();
        }

        return System.IO.Path.GetExtension(entry.Name).ToLowerInvariant() switch
        {
            ".png" or ".jpg" or ".jpeg" or ".gif" or ".svg" or ".webp" => new Icons.Regular.Size16.Image(),
            ".log" or ".txt" or ".md" or ".json" or ".xml" or ".csv" or ".yml" or ".yaml" => new Icons.Regular.Size16.DocumentText(),
            _ => new Icons.Regular.Size16.Document()
        };
    }

    private sealed record FileEntry(
        string Name,
        string RelativePath,
        bool IsDirectory,
        long Size,
        DateTimeOffset Modified,
        string Type);

    private sealed record PreviewState(FileEntry Entry, DashboardContent Content);
}
