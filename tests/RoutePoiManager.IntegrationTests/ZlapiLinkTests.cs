using System.Net.Http.Json;
using RoutePoiManager.Api;

namespace RoutePoiManager.IntegrationTests;

[Collection(IntegrationCollection.Name)]
public sealed class ZlapiLinkTests(PostgresFixture pg)
{
    [Fact]
    public async Task Links_offer_the_default_zlapi_link_without_sign_in()
    {
        Assert.Equal(AppOptions.DefaultZlapiUrl, await ZlapiUrlAsync(settings: null));
    }

    [Fact]
    public async Task Links_offer_the_configured_zlapi_link()
    {
        Assert.Equal("https://zlapi.example.org/app",
            await ZlapiUrlAsync(new Dictionary<string, string> { ["App:ZlapiUrl"] = " https://zlapi.example.org/app " }));
    }

    [Fact]
    public async Task Empty_setting_hides_the_zlapi_link()
    {
        Assert.Null(await ZlapiUrlAsync(new Dictionary<string, string> { ["App:ZlapiUrl"] = "" }));
    }

    [Theory]
    [InlineData("not a url")]
    [InlineData("javascript:alert(1)")]
    [InlineData("ftp://zlapi.example.org/")]
    public void Invalid_or_non_http_values_fall_back_to_the_default(string configured)
    {
        Assert.Equal(AppOptions.DefaultZlapiUrl, AppOptions.ResolveZlapiUrl(configured));
    }

    private async Task<string?> ZlapiUrlAsync(IReadOnlyDictionary<string, string>? settings)
    {
        await using var suunto = new MockSuuntoFactory();
        await using var api = new ApiFactory(pg, suunto, settings: settings);
        // No sign-in: the login page reads this too.
        var links = await api.CreateBrowser().GetFromJsonAsync<AppLinksResponse>("/api/links");
        return links!.ZlapiUrl;
    }
}
