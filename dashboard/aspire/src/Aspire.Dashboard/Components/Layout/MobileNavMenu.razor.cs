// Licensed to the .NET Foundation under one or more agreements.
// The .NET Foundation licenses this file to you under the MIT license.

using System.Text.RegularExpressions;
using Aspire.Dashboard.Components.Files;
using Aspire.Dashboard.Localization;
using Aspire.Dashboard.Resources;
using Aspire.Dashboard.Utils;
using Microsoft.AspNetCore.Components;
using Microsoft.Extensions.Localization;
using Microsoft.JSInterop;
using Icons = Microsoft.FluentUI.AspNetCore.Components.Icons;

namespace Aspire.Dashboard.Components.Layout;

public partial class MobileNavMenu : ComponentBase, IAsyncDisposable
{
    internal const string MobileNavMenuId = "dashboard-mobile-nav-menu";

    private IJSObjectReference? _keyboardNavigation;
    private DotNetObjectReference<MobileNavMenu>? _mobileNavMenuReference;
    private bool _keyboardNavigationInitializing;
    private bool _disposed;

    [Parameter, EditorRequired]
    public required bool IsNavMenuOpen { get; set; }

    [Parameter]
    public bool HasResourceTerminals { get; set; }

    [Parameter]
    public NavigationAvailability Availability { get; set; } = NavigationAvailability.Default;

    [Parameter, EditorRequired]
    public required Action CloseNavMenu { get; set; }

    [Parameter, EditorRequired]
    public required Func<Task> LaunchHelpAsync { get; set; }

    [Parameter, EditorRequired]
    public required Func<Task> LaunchAIAgentsAsync { get; set; }

    [Parameter, EditorRequired]
    public required bool IsAgentHelpEnabled { get; set; }

    [Parameter, EditorRequired]
    public required Func<Task> LaunchNotificationsAsync { get; set; }

    [Parameter, EditorRequired]
    public required Func<Task> LaunchSettingsAsync { get; set; }

    [Inject]
    public required NavigationManager NavigationManager { get; init; }

    [Inject]
    public required IDashboardClient DashboardClient { get; init; }

    [Inject]
    public required IStringLocalizer<Resources.Layout> Loc { get; init; }

    [Inject]
    public required IStringLocalizer<Resources.StructuredLogs> StructuredLogsLoc { get; init; }

    [Inject]
    public required IStringLocalizer<RaMonitorStrings> RaLoc { get; init; }

    [Inject]
    public required DashboardLabelService DashboardLabels { get; init; }

    [Inject]
    public required FileBrowserRootService FileBrowserRoots { get; init; }

    [Inject]
    public required IJSRuntime JS { get; init; }

    private Task NavigateToAsync(string url)
    {
        NavigationManager.NavigateTo(url);
        return Task.CompletedTask;
    }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        if (!_disposed && IsNavMenuOpen && _keyboardNavigation is null && !_keyboardNavigationInitializing)
        {
            _keyboardNavigationInitializing = true;
            try
            {
                _mobileNavMenuReference ??= DotNetObjectReference.Create(this);
                var keyboardNavigation = await JS.InvokeAsync<IJSObjectReference>("initializeMobileNavMenuKeyboardNavigation", _mobileNavMenuReference, MobileNavMenuId);
                if (_disposed || !IsNavMenuOpen)
                {
                    await DisposeKeyboardNavigationAsync(keyboardNavigation);
                }
                else
                {
                    _keyboardNavigation = keyboardNavigation;
                }
            }
            finally
            {
                _keyboardNavigationInitializing = false;
            }
        }
        else if (!IsNavMenuOpen && _keyboardNavigation is not null)
        {
            await DisposeKeyboardNavigationAsync();
        }
    }

    public async ValueTask DisposeAsync()
    {
        _disposed = true;
        await DisposeKeyboardNavigationAsync();
        _mobileNavMenuReference?.Dispose();
    }

    [JSInvokable]
    public async Task CloseMobileNavMenuFromKeyboardAsync()
    {
        CloseNavMenu();
        await JS.InvokeVoidAsync("focusElement", MainLayout.NavigationButtonId);
    }

    [JSInvokable]
    public Task CloseMobileNavMenuFromFocusLossAsync()
    {
        CloseNavMenu();
        return Task.CompletedTask;
    }

    private async ValueTask DisposeKeyboardNavigationAsync()
    {
        if (_keyboardNavigation is { } keyboardNavigation)
        {
            _keyboardNavigation = null;
            await DisposeKeyboardNavigationAsync(keyboardNavigation);
        }
    }

    private async ValueTask DisposeKeyboardNavigationAsync(IJSObjectReference keyboardNavigation)
    {
        try
        {
            await JS.InvokeVoidAsync("disposeMobileNavMenuKeyboardNavigation", keyboardNavigation);
        }
        catch (JSDisconnectedException)
        {
            // The Blazor circuit can disconnect while the layout is being disposed.
            // In that case the browser listener is already gone with the page.
        }

        await JSInteropHelpers.SafeDisposeAsync(keyboardNavigation);
    }

    private IEnumerable<MobileNavMenuEntry> GetMobileNavMenuEntries()
    {
        if (DashboardClient.IsEnabled)
        {
            if (HasResourceTerminals)
            {
                yield return new MobileNavMenuEntry(
                    Loc[nameof(Resources.Layout.NavMenuTerminalsTab)],
                    () => NavigateToAsync(DashboardUrls.TerminalsUrl()),
                    DesktopNavMenu.TerminalsIcon(),
                    ActiveIcon: DesktopNavMenu.TerminalsIcon(active: true),
                    LinkMatchRegex: GetNonIndexPageRegex(DashboardUrls.TerminalsUrl())
                );
            }
        }

        // Site-level links (Aspire repo, help, AI agents) are replaced by the
        // dashboard tabs: on a narrow screen this menu is the page navigation.
        var structuredLogsUrl = DashboardUrls.StructuredLogsUrl();
        yield return new MobileNavMenuEntry(
            DashboardLabels.Resolve("StructuredLogs", StructuredLogsLoc[nameof(Resources.StructuredLogs.StructuredLogsHeader)]),
            () => NavigateToAsync(structuredLogsUrl),
            DesktopNavMenu.StructuredLogsIcon(),
            ActiveIcon: DesktopNavMenu.StructuredLogsIcon(active: true),
            LinkMatchRegex: GetNonIndexPageRegex(structuredLogsUrl)
        );

        var tracesUrl = DashboardUrls.TracesUrl();
        yield return new MobileNavMenuEntry(
            DashboardLabels.Resolve("Traces", Loc[nameof(Resources.Layout.NavMenuTracesTab)]),
            () => NavigateToAsync(tracesUrl),
            DesktopNavMenu.TracesIcon(),
            ActiveIcon: DesktopNavMenu.TracesIcon(active: true),
            LinkMatchRegex: GetNonIndexPageRegex(tracesUrl)
        );

        var metricsUrl = DashboardUrls.MetricsUrl();
        yield return new MobileNavMenuEntry(
            DashboardLabels.Resolve("Metrics", Loc[nameof(Resources.Layout.NavMenuMetricsTab)]),
            () => NavigateToAsync(metricsUrl),
            DesktopNavMenu.MetricsIcon(),
            ActiveIcon: DesktopNavMenu.MetricsIcon(active: true),
            LinkMatchRegex: GetNonIndexPageRegex(metricsUrl)
        );

        var managementUrl = DashboardUrls.ManagementUrl();
        yield return new MobileNavMenuEntry(
            DashboardLabels.Resolve("Management", RaLoc["ManagementTitle"]),
            () => NavigateToAsync(managementUrl),
            new Icons.Regular.Size24.Settings(),
            ActiveIcon: new Icons.Filled.Size24.Settings(),
            LinkMatchRegex: GetNonIndexPageRegex(managementUrl)
        );

        var searchUrl = DashboardUrls.SearchUrl();
        yield return new MobileNavMenuEntry(
            DashboardLabels.Resolve("Search", RaLoc["SearchTitle"]),
            () => NavigateToAsync(searchUrl),
            new Icons.Regular.Size24.Search(),
            ActiveIcon: new Icons.Filled.Size24.Search(),
            LinkMatchRegex: GetNonIndexPageRegex(searchUrl)
        );

        if (FileBrowserRoots.Roots.Count > 0)
        {
            var filesUrl = DashboardUrls.FilesUrl();
            yield return new MobileNavMenuEntry(
                FileBrowserRoots.Title,
                () => NavigateToAsync(filesUrl),
                new Icons.Regular.Size24.Folder(),
                ActiveIcon: new Icons.Filled.Size24.Folder(),
                LinkMatchRegex: GetNonIndexPageRegex(filesUrl)
            );
        }

        yield return new MobileNavMenuEntry(
            Loc[nameof(Resources.Layout.MainLayoutLaunchNotifications)],
            LaunchNotificationsAsync,
            new Icons.Regular.Size24.Alert()
        );

        yield return new MobileNavMenuEntry(
            Loc[nameof(Resources.Layout.MainLayoutLaunchSettings)],
            LaunchSettingsAsync,
            new Icons.Regular.Size24.Settings()
        );
    }

    private static Regex GetNonIndexPageRegex(params string[] pageRelativeBasePaths)
    {
        var alternatives = pageRelativeBasePaths
            .Select(Regex.Escape)
            .Select(path => $"{path}(\\?.*)?|{path}/.+");
        return new Regex($"^({string.Join("|", alternatives)})$", LinkMatchRegexOptions);
    }

    private const RegexOptions LinkMatchRegexOptions = RegexOptions.CultureInvariant | RegexOptions.IgnoreCase;
}
