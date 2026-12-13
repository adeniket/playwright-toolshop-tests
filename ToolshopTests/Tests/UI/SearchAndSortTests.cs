using Microsoft.Playwright;
using NUnit.Framework;
using ToolshopTests.Pages;
using ToolshopTests.Support;

namespace ToolshopTests.Tests.UI;

[TestFixture, Category("UI")]
public class SearchAndSortTests : UiTestBase
{
    private HomePage _home = null!;

    [SetUp]
    public async Task OpenHome()
    {
        _home = new HomePage(Page);
        await _home.OpenAsync();
    }

    [Test]
    public async Task Search_ReturnsOnlyMatchingProducts()
    {
        await _home.SearchAsync("hammer");

        await Expect(_home.SearchCaption).ToContainTextAsync("hammer");
        var names = await _home.GetProductNamesAsync();
        Assert.That(names, Is.Not.Empty);
        Assert.That(names, Has.All.Contains("Hammer").IgnoreCase);
    }

    [Test]
    public async Task Search_WithUnknownTerm_ShowsNoResultsMessage()
    {
        await _home.SearchAsync("xyz-no-such-tool");

        await Expect(_home.NoResults).ToBeVisibleAsync();
        await Expect(_home.ProductNames).ToHaveCountAsync(0);
    }

    [TestCase("name,asc")]
    [TestCase("name,desc")]
    public async Task SortByName_OrdersProductsAlphabetically(string sort)
    {
        await _home.SortByAsync(sort);

        var names = await _home.GetProductNamesAsync();
        var expected = sort.EndsWith("asc")
            ? names.OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            : names.OrderByDescending(n => n, StringComparer.OrdinalIgnoreCase);
        Assert.That(names, Is.EqualTo(expected));
    }

    [TestCase("price,asc")]
    [TestCase("price,desc")]
    public async Task SortByPrice_OrdersProductsByPrice(string sort)
    {
        await _home.SortByAsync(sort);

        var prices = await _home.GetProductPricesAsync();
        Assert.That(prices, sort.EndsWith("asc") ? Is.Ordered.Ascending : Is.Ordered.Descending);
    }

    [Test]
    public async Task CategoryFilter_ShowsOnlyProductsInThatCategory()
    {
        await _home.FilterByCategoryAsync("Hammer");

        var names = await _home.GetProductNamesAsync();
        Assert.That(names, Is.Not.Empty);
        Assert.That(names, Has.All.Contains("Hammer").IgnoreCase);
    }
}
