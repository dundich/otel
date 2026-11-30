using System.Globalization;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Localization;

namespace Aspire.Dashboard.Localization;

/// <summary>
/// Overrides default dashboard labels (tab names and other UI defaults) from
/// configuration. Keys are stable label ids, documented in docs/di.md.
/// </summary>
/// <remarks>
/// <para>
/// A scalar value replaces the label verbatim for every culture:
/// <c>Dashboard:Labels:Management=Контроль</c>.
/// </para>
/// <para>
/// A section with culture keys replaces the label for the matching culture and
/// falls back to the neutral resource otherwise:
/// <c>Dashboard:Labels:Management:ru=Контроль</c>.
/// The scalar form wins when both are configured.
/// </para>
/// </remarks>
public sealed class DashboardLabelService(IConfiguration configuration)
{
    public const string ConfigurationPath = "Dashboard:Labels";

    /// <summary>
    /// Returns the configured label or <paramref name="fallback"/> when the key
    /// is not configured for the current UI culture.
    /// </summary>
    public string Resolve(string key, string fallback)
    {
        var section = configuration.GetSection($"{ConfigurationPath}:{key}");

        // Scalar value: direct text, deliberately not localized.
        if (!string.IsNullOrWhiteSpace(section.Value))
        {
            return section.Value;
        }

        foreach (var culture in GetCultureCandidates(CultureInfo.CurrentUICulture))
        {
            var value = section[culture];
            if (!string.IsNullOrWhiteSpace(value))
            {
                return value;
            }
        }

        return fallback;
    }

    /// <summary>Resource-backed fallback, resolved for the current UI culture.</summary>
    public string Resolve(string key, LocalizedString fallback) =>
        Resolve(key, fallback.Value);

    private static IEnumerable<string> GetCultureCandidates(CultureInfo culture)
    {
        // Most specific first: ru-RU, then ru, then the neutral parent.
        if (!string.IsNullOrEmpty(culture.Name))
        {
            yield return culture.Name;
        }

        if (!string.IsNullOrEmpty(culture.TwoLetterISOLanguageName))
        {
            yield return culture.TwoLetterISOLanguageName;
        }

        if (!string.IsNullOrEmpty(culture.Parent.Name) &&
            !string.Equals(culture.Parent.Name, culture.Name, StringComparison.OrdinalIgnoreCase))
        {
            yield return culture.Parent.Name;
        }

        // Explicit culture-neutral fallback inside a structured section.
        yield return "Default";
    }
}
