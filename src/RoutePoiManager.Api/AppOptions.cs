using System.ComponentModel.DataAnnotations;

namespace RoutePoiManager.Api;

/// <summary>Links to companion apps, for the login page and the main menu. A null URL hides that link.</summary>
public sealed record AppLinksResponse(string? ZlapiUrl);

public sealed class AppOptions
{
    public const string Section = "App";

    /// <summary>Origin the user's browser uses for the SPA; login redirects back here.</summary>
    [Required, Url] public string PublicBaseUrl { get; set; } = "http://localhost:5080";

    /// <summary>Reject OAuth callbacks whose <c>state</c> doesn't match. Only turn off if Suunto
    /// turns out not to echo <c>state</c> back (see PLAN.md, risks).</summary>
    public bool RequireOAuthState { get; set; } = true;

    public const string DefaultZlapiUrl = "https://zlapi.onrender.com/";

    /// <summary>The companion zlAPI app, linked from the login page and the main menu. Empty hides the link; an invalid or
    /// non-http(s) value falls back to <see cref="DefaultZlapiUrl"/>.</summary>
    public string? ZlapiUrl { get; set; } = DefaultZlapiUrl;

    /// <summary>The zlAPI link to show, or null to hide it.</summary>
    public static string? ResolveZlapiUrl(string? configured)
    {
        if (configured is null) return DefaultZlapiUrl;
        var value = configured.Trim();
        if (value.Length == 0) return null;
        return Uri.TryCreate(value, UriKind.Absolute, out var uri) && (uri.Scheme == Uri.UriSchemeHttps || uri.Scheme == Uri.UriSchemeHttp)
            ? uri.ToString()
            : DefaultZlapiUrl;
    }
}
