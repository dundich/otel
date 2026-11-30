using System.Globalization;
using System.Text.Json;
using Aspire.Dashboard.Components.Content;
using Aspire.Dashboard.Management;
using Aspire.Dashboard.Model;
using Aspire.Dashboard.Resources;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using MessageBarIntent = Microsoft.FluentUI.AspNetCore.Components.MessageBarIntent;

namespace Aspire.Dashboard.Components.Pages;

public partial class Management : ComponentBase, IDisposable, IAsyncDisposable
{
    private List<PanelState> _states = [];
    private readonly List<CancellationTokenSource> _refreshTokens = [];
    private PanelsResponse? _data;
    private string _selectedSource = string.Empty;
    private string? _loadError;
    private bool _loading;
    private bool _disposed;
    private IJSObjectReference? _jsModule;
    private string? _groupNavSignature;

    [Inject]
    public required ManagementPanelService ManagementPanels { get; init; }

    [Inject]
    public required IJSRuntime JS { get; init; }

    [Inject]
    public required IStringLocalizer<RaMonitorStrings> Loc { get; init; }

    [Inject]
    public required INotificationService NotificationService { get; init; }

    [Inject]
    public required NavigationManager NavigationManager { get; init; }

    [Parameter]
    public string? ResourceName { get; set; }

    private IEnumerable<string> Sources =>
        _data?.Sources.Select(source => source.Name) ?? [];

    private IEnumerable<PanelState> VisibleStates =>
        string.IsNullOrEmpty(_selectedSource)
            ? _states
            : _states.Where(state => string.Equals(state.Source, _selectedSource, StringComparison.OrdinalIgnoreCase));

    /// <summary>
    /// Panels grouped into sections. Group order follows the lowest panel order,
    /// so an explicit panel order also orders its section.
    /// </summary>
    private IEnumerable<PanelGroup> GroupedStates =>
        VisibleStates
            .GroupBy(state => GetGroup(state.Panel), StringComparer.OrdinalIgnoreCase)
            .Select(group => new PanelGroup(
                group.Key,
                group.OrderBy(state => state.Panel.Order)
                    .ThenBy(state => state.Source, StringComparer.OrdinalIgnoreCase)
                    .ThenBy(state => state.Panel.Title, StringComparer.OrdinalIgnoreCase)
                    .ToList()))
            .OrderBy(group => group.States[0].Panel.Order)
            .ThenBy(group => group.Title, StringComparer.OrdinalIgnoreCase);

    private string GetGroup(PanelDto panel) =>
        !string.IsNullOrWhiteSpace(panel.Group)
            ? panel.Group.Trim()
            : string.Equals(panel.Kind, "search", StringComparison.OrdinalIgnoreCase)
                ? Loc["SearchDefaultGroup"]
                : Loc["ManagementTitle"];

    /// <summary>
    /// Anchor id of a group section. Groups are indexed in the same order as
    /// <see cref="GroupedStates"/>, so both the section and its sidebar link
    /// resolve to the same element.
    /// </summary>
    private static string GroupAnchor(int index) => $"management-group-{index}";

    private string PanelCount(int count)
    {
        var key = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ru"
            ? count % 10 == 1 && count % 100 != 11
                ? "ManagementPanelCountOne"
                : count % 10 is >= 2 and <= 4 && count % 100 is < 12 or > 14
                    ? "ManagementPanelCountFew"
                    : "ManagementPanelCountMany"
            : count == 1
                ? "ManagementPanelCountOne"
                : "ManagementPanelCountMany";

        return string.Format(CultureInfo.CurrentCulture, Loc[key], count);
    }

    protected override Task OnInitializedAsync() => LoadAsync();

    protected override async Task OnParametersSetAsync()
    {
        _selectedSource = ResourceName ?? string.Empty;

        if (_data is null)
        {
            await LoadAsync();
        }
    }

    private void OnFilterChanged(ChangeEventArgs args)
    {
        _selectedSource = args.Value?.ToString() ?? string.Empty;

        var url = string.IsNullOrEmpty(_selectedSource)
            ? "/management"
            : $"/management/resource/{Uri.EscapeDataString(_selectedSource)}";

        NavigationManager.NavigateTo(url, replace: true);
    }

    private async Task LoadAsync()
    {
        _loading = true;
        _loadError = null;

        try
        {
            _data = await ManagementPanels.GetPanelsAsync();

            _states = BuildStates(_data);

            if (!string.IsNullOrEmpty(_selectedSource) &&
                !_data.Sources.Any(source => string.Equals(source.Name, _selectedSource, StringComparison.OrdinalIgnoreCase)))
            {
                _selectedSource = string.Empty;
            }
        }
        catch (Exception ex)
        {
            _loadError = ex.Message;
        }
        finally
        {
            _loading = false;
        }

        if (!_disposed && _loadError is null)
        {
            RestartAutoRefresh();
        }
    }

    private static List<PanelState> BuildStates(PanelsResponse data)
    {
        var states = new List<PanelState>();

        foreach (var source in data.Sources)
        {
            foreach (var panel in source.Panels)
            {
                if (string.Equals(panel.Kind, "search", StringComparison.OrdinalIgnoreCase))
                {
                    // Search panels belong to the «Поиск» tab.
                    continue;
                }

                var state = new PanelState(
                    source.Name,
                    panel,
                    source.PublicUrl);

                ApplyPanelValues(state, panel);
                states.Add(state);
            }
        }

        // Panels are ordered globally by the SDK Order, not by source name, so
        // a low-order panel (for example «Миграции») is shown first.
        return states
            .OrderBy(state => state.Panel.Order)
            .ThenBy(state => state.Source, StringComparer.OrdinalIgnoreCase)
            .ThenBy(state => state.Panel.Title, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    private static void ApplyPanelValues(PanelState state, PanelDto panel)
    {
        state.Text.Clear();
        state.Bools.Clear();
        state.Edited.Clear();

        foreach (var field in panel.Fields)
        {
            ApplyFieldValue(state, field);
        }
    }

    private static void ApplyFieldValue(PanelState state, FieldDto field)
    {
        if (field.InputType == "bool")
        {
            state.Bools[field.Name] = field.Value.ValueKind is JsonValueKind.True;
            return;
        }

        state.Text[field.Name] = field.Value.ValueKind switch
        {
            JsonValueKind.String => field.Value.GetString() ?? string.Empty,
            JsonValueKind.Null or JsonValueKind.Undefined => string.Empty,
            _ => field.Value.ToString()
        };
    }

    /// <summary>
    /// Auto-refresh updates only readonly values and fields the user hasn't
    /// edited, so an in-progress form edit is not overwritten every tick.
    /// </summary>
    private static void ApplyAutoRefreshValues(PanelState state, PanelDto panel)
    {
        var names = panel.Fields.Select(field => field.Name).ToHashSet(StringComparer.OrdinalIgnoreCase);

        foreach (var key in state.Text.Keys.Where(key => !names.Contains(key)).ToArray())
        {
            state.Text.Remove(key);
        }

        foreach (var key in state.Bools.Keys.Where(key => !names.Contains(key)).ToArray())
        {
            state.Bools.Remove(key);
        }

        foreach (var field in panel.Fields)
        {
            if (field.InputType != "readonly" && state.Edited.Contains(field.Name))
            {
                continue;
            }

            ApplyFieldValue(state, field);
        }
    }

    private void RestartAutoRefresh()
    {
        foreach (var token in _refreshTokens)
        {
            token.Cancel();
            token.Dispose();
        }

        _refreshTokens.Clear();

        foreach (var state in _states)
        {
            if (state.Panel.RefreshIntervalMs is not int intervalMs || intervalMs < 100)
            {
                continue;
            }

            var cts = new CancellationTokenSource();
            _refreshTokens.Add(cts);
            _ = AutoRefreshLoopAsync(state, TimeSpan.FromMilliseconds(intervalMs), cts.Token);
        }
    }

    private async Task AutoRefreshLoopAsync(PanelState state, TimeSpan interval, CancellationToken cancellationToken)
    {
        try
        {
            using var timer = new PeriodicTimer(interval);
            while (await timer.WaitForNextTickAsync(cancellationToken).ConfigureAwait(false))
            {
                if (state.Busy)
                {
                    continue;
                }

                await InvokeAsync(() => RefreshPanelAsync(state, cancellationToken));
            }
        }
        catch (OperationCanceledException)
        {
            // Page disposed or panels reloaded.
        }
    }

    private async Task RefreshPanelAsync(PanelState state, CancellationToken cancellationToken)
    {
        if (state.Busy || cancellationToken.IsCancellationRequested)
        {
            return;
        }

        try
        {
            var panel = await ManagementPanels.GetPanelAsync(
                state.Source,
                state.Panel.Id,
                cancellationToken);

            if (panel is null || cancellationToken.IsCancellationRequested)
            {
                return;
            }

            state.Panel = panel;
            ApplyAutoRefreshValues(state, panel);
            StateHasChanged();
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            // ignore
        }
        catch
        {
            // Keep the last known values; the next tick retries.
        }
    }

    public void Dispose()
    {
        _disposed = true;

        foreach (var token in _refreshTokens)
        {
            token.Cancel();
            token.Dispose();
        }

        _refreshTokens.Clear();
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        // Auto-refresh re-renders the page every second, so the sidebar is
        // re-initialised only when the set of groups actually changes.
        var signature = BuildGroupNavSignature();

        if (string.Equals(signature, _groupNavSignature, StringComparison.Ordinal))
        {
            return;
        }

        _groupNavSignature = signature;

        if (_loading || _loadError is not null || !GroupedStates.Skip(1).Any())
        {
            return;
        }

        try
        {
            var module = await GetJsModuleAsync();
            await module.InvokeVoidAsync("initGroupNav", ".management-nav", ".management-content");
        }
        catch (JSDisconnectedException)
        {
            // The browser circuit is gone; the sidebar is not needed anymore.
        }
    }

    private async Task<IJSObjectReference> GetJsModuleAsync() =>
        _jsModule ??= await JS.InvokeAsync<IJSObjectReference>(
            "import",
            $"/{Assets["Components/Pages/Management.razor.js"]}");

    private string BuildGroupNavSignature() =>
        string.Join('\u001f', GroupedStates.Select(group => group.Title));

    private async Task SetExpandedAsync(bool expanded)
    {
        try
        {
            var module = await GetJsModuleAsync();
            await module.InvokeVoidAsync("setAllExpanded", ".management-content", expanded);
        }
        catch (JSDisconnectedException)
        {
            // ignore
        }
    }

    private async Task ScrollToGroupAsync(string anchor)
    {
        try
        {
            var module = await GetJsModuleAsync();
            await module.InvokeVoidAsync("scrollToGroup", anchor);
        }
        catch (JSDisconnectedException)
        {
            // ignore
        }
    }

    public async ValueTask DisposeAsync()
    {
        Dispose();

        if (_jsModule is not null)
        {
            try
            {
                await _jsModule.InvokeVoidAsync("disposeGroupNav");
                await _jsModule.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // ignore
            }
            catch (ObjectDisposedException)
            {
                // ignore
            }
        }
    }

    private static string GetInputType(FieldDto field) => field.InputType switch
    {
        "date" => "date",
        "int" or "number" => "number",
        _ => "text"
    };

    private static string GetStep(FieldDto field) => field.InputType switch
    {
        "int" => "1",
        "number" => "any",
        _ => "any"
    };

    private static void SetText(PanelState state, FieldDto field, ChangeEventArgs args)
    {
        state.Text[field.Name] = args.Value?.ToString() ?? string.Empty;
        state.Edited.Add(field.Name);
    }

    private static void SetBool(PanelState state, FieldDto field, ChangeEventArgs args)
    {
        state.Bools[field.Name] = args.Value is bool value && value;
        state.Edited.Add(field.Name);
    }

    private async Task RunAsync(PanelState state, ActionDto action)
    {
        if (action.RequireConfirm)
        {
            var confirmed = await JS.InvokeAsync<bool>("confirm", $"{action.Label}?");
            if (!confirmed)
            {
                return;
            }
        }

        state.Busy = true;
        state.RunningAction = action.Name;
        state.Status = $"{action.Label}…";
        state.Success = true;
        state.Result = null;

        try
        {
            var values = BuildValues(state);
            var outcome = await ManagementPanels.ExecuteActionAsync(
                state.Source,
                state.Panel.Id,
                action.Name,
                values);

            if (!outcome.IsSuccessStatusCode || outcome.Result is null)
            {
                state.Success = false;
                state.Status = $"HTTP {outcome.StatusCode}: {outcome.Body}";
            }
            else
            {
                state.Success = outcome.Result.Success;
                state.Result = outcome.Result.ToDashboardContent();
                state.Status = state.Result is { } content
                    ? Summarize(content)
                    : outcome.Result.Success ? Loc["ManagementDone"] : Loc["ManagementError"];

                if (outcome.Result.Panel is not null)
                {
                    // The action response carries the full panel snapshot. Replace all
                    // field values, not only the ones that were edited.
                    state.Panel = outcome.Result.Panel;
                    ApplyPanelValues(state, outcome.Result.Panel);
                }
            }
        }
        catch (Exception ex)
        {
            state.Success = false;
            state.Result = null;
            state.Status = Loc["ManagementErrorFormat", ex.Message];
        }
        finally
        {
            state.Busy = false;
            state.RunningAction = null;
            AddNotification(state, action);
        }
    }

    private static Dictionary<string, object?> BuildValues(PanelState state)
    {
        var values = new Dictionary<string, object?>();

        foreach (var field in state.Panel.Fields)
        {
            if (field.InputType == "readonly")
            {
                // Display-only value: the app decides its own state.
                continue;
            }

            if (field.InputType == "bool")
            {
                values[field.Name] = state.Bools.GetValueOrDefault(field.Name);
                continue;
            }

            var text = state.Text.GetValueOrDefault(field.Name);

            values[field.Name] = field.InputType switch
            {
                "int" => int.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer)
                    ? integer
                    : null,
                "number" => decimal.TryParse(text, NumberStyles.Number, CultureInfo.InvariantCulture, out var number)
                    ? number
                    : null,
                _ => text
            };
        }

        return values;
    }

    private void AddNotification(PanelState state, ActionDto action)
    {
        NotificationService.AddNotification(new NotificationEntry
        {
            Title = $"{state.Source} · {state.Panel.Title} · {action.Label}",
            Body = state.Status ?? (state.Success ? Loc["ManagementDone"] : Loc["ManagementError"]),
            Content = state.Result,
            Intent = state.Success ? MessageBarIntent.Success : MessageBarIntent.Error,
            Timestamp = DateTimeOffset.Now
        });
    }

    private static string Summarize(DashboardContent content)
    {
        var type = ContentViewerRegistry.Normalize(content.Type);

        if (type == DashboardContentTypes.Markdown)
        {
            var heading = content.Content
                .Split('\n')
                .Select(line => line.Trim())
                .FirstOrDefault(line => line.StartsWith('#'));

            return string.IsNullOrEmpty(heading)
                ? "Markdown"
                : heading.TrimStart('#', ' ').Trim();
        }

        if (type == DashboardContentTypes.Json)
        {
            return "JSON";
        }

        var text = content.Content.ReplaceLineEndings(" ").Trim();
        return text.Length <= 240 ? text : $"{text[..240]}…";
    }

    private sealed class PanelGroup(string title, List<PanelState> states)
    {
        public string Title { get; } = title;
        public List<PanelState> States { get; } = states;
    }

    private sealed class PanelState
    {
        public PanelState(
            string source,
            PanelDto panel,
            string publicUrl)
        {
            Source = source;
            Panel = panel;
            PublicUrl = publicUrl;
        }

        public string Source { get; }
        public PanelDto Panel { get; set; }
        public string PublicUrl { get; }
        public Dictionary<string, string> Text { get; } = new(StringComparer.OrdinalIgnoreCase);
        public Dictionary<string, bool> Bools { get; } = new(StringComparer.OrdinalIgnoreCase);
        public HashSet<string> Edited { get; } = new(StringComparer.OrdinalIgnoreCase);
        public bool Busy { get; set; }
        public string? RunningAction { get; set; }
        public bool Success { get; set; }
        public DashboardContent? Result { get; set; }
        public string? Status { get; set; }
    }
}
