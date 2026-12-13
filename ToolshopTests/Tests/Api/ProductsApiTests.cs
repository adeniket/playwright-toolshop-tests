using System.Text.Json;
using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using ToolshopTests.Support;
using ToolshopTests.TestData;

namespace ToolshopTests.Tests.Api;

/// <summary>API tests with Playwright's request context: no browser needed.</summary>
[TestFixture, Category("API")]
public class ProductsApiTests : PlaywrightTest
{
    private IAPIRequestContext _api = null!;

    [SetUp]
    public async Task CreateApiContext() =>
        _api = await Playwright.APIRequest.NewContextAsync(new()
        {
            BaseURL = Settings.ApiUrl,
            ExtraHTTPHeaders = new Dictionary<string, string> { ["Accept"] = "application/json" },
        });

    [TearDown]
    public async Task DisposeApiContext() => await _api.DisposeAsync();

    [Test]
    public async Task GetProducts_ReturnsPagedListWithRequiredFields()
    {
        var response = await _api.GetAsync("/products?page=1");

        Assert.That(response.Status, Is.EqualTo(200));
        var body = await Json(response);
        Assert.That(body.GetProperty("current_page").GetInt32(), Is.EqualTo(1));
        var products = body.GetProperty("data").EnumerateArray().ToList();
        Assert.That(products, Is.Not.Empty);
        foreach (var p in products)
        {
            Assert.That(p.GetProperty("id").GetString(), Is.Not.Empty);
            Assert.That(p.GetProperty("name").GetString(), Is.Not.Empty);
            Assert.That(p.GetProperty("price").GetDecimal(), Is.GreaterThan(0));
        }
    }

    [Test]
    public async Task SearchProducts_ReturnsOnlyMatches()
    {
        var response = await _api.GetAsync("/products/search?q=hammer");

        Assert.That(response.Status, Is.EqualTo(200));
        var names = (await Json(response)).GetProperty("data").EnumerateArray()
            .Select(p => p.GetProperty("name").GetString()!).ToList();
        Assert.That(names, Is.Not.Empty);
        Assert.That(names, Has.All.Contains("Hammer").IgnoreCase);
    }

    [Test]
    public async Task GetProductById_MatchesTheListing()
    {
        var first = (await Json(await _api.GetAsync("/products?page=1"))).GetProperty("data")[0];
        var id = first.GetProperty("id").GetString();

        var response = await _api.GetAsync($"/products/{id}");

        Assert.That(response.Status, Is.EqualTo(200));
        var product = await Json(response);
        Assert.That(product.GetProperty("name").GetString(), Is.EqualTo(first.GetProperty("name").GetString()));
        Assert.That(product.GetProperty("price").GetDecimal(), Is.EqualTo(first.GetProperty("price").GetDecimal()));
    }

    [Test]
    public async Task GetProduct_WithUnknownId_Returns404()
    {
        var response = await _api.GetAsync("/products/does-not-exist");

        Assert.That(response.Status, Is.EqualTo(404));
    }

    [Test]
    public async Task Login_WithValidCredentials_ReturnsBearerToken()
    {
        var response = await _api.PostAsync("/users/login", new()
        {
            DataObject = new { email = Users.CustomerEmail, password = Users.CustomerPassword },
        });

        Assert.That(response.Status, Is.EqualTo(200));
        var body = await Json(response);
        Assert.That(body.GetProperty("access_token").GetString(), Is.Not.Empty);
        Assert.That(body.GetProperty("token_type").GetString(), Is.EqualTo("bearer").IgnoreCase);
    }

    [Test]
    public async Task Login_WithUnknownAccount_Returns401()
    {
        var response = await _api.PostAsync("/users/login", new()
        {
            DataObject = new { email = Users.UnknownEmail, password = "wrong" },
        });

        Assert.That(response.Status, Is.EqualTo(401));
    }

    [Test]
    public async Task GetProfile_WithoutToken_Returns401()
    {
        var response = await _api.GetAsync("/users/me");

        Assert.That(response.Status, Is.EqualTo(401));
    }

    private static async Task<JsonElement> Json(IAPIResponse response) =>
        (await response.JsonAsync())!.Value;
}
