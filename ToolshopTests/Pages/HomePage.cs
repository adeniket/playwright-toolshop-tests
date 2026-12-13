using Microsoft.Playwright;

namespace ToolshopTests.Pages;

/// <summary>The product listing: search, sort, filters and product cards.</summary>
public class HomePage(IPage page)
{
    private ILocator SearchBox => page.GetByTestId("search-query");
    private ILocator SearchButton => page.GetByTestId("search-submit");
    private ILocator SortSelect => page.GetByTestId("sort");
    public ILocator ProductNames => page.GetByTestId("product-name");
    public ILocator ProductPrices => page.GetByTestId("product-price");
    public ILocator SearchCaption => page.GetByTestId("search-caption");
    public ILocator NoResults => page.GetByTestId("no-results");

    public async Task OpenAsync()
    {
        await page.GotoAsync("/");
        await ProductNames.First.WaitForAsync();
    }

    public async Task SearchAsync(string term)
    {
        // The search box may fire its own request while typing, so wait around both steps.
        await WaitForProductsReload(async () =>
        {
            await SearchBox.FillAsync(term);
            await SearchButton.ClickAsync();
        });
        await page.GetByTestId("search-caption").WaitForAsync();
    }

    public async Task SortByAsync(string value) =>
        await WaitForProductsReload(() => SortSelect.SelectOptionAsync(value));

    public async Task FilterByCategoryAsync(string category) =>
        await WaitForProductsReload(() => page.GetByLabel(category, new() { Exact = true }).CheckAsync());

    public async Task OpenProductAsync(string name) =>
        await ProductNames.Filter(new() { HasText = name }).First.ClickAsync();

    public async Task<IReadOnlyList<string>> GetProductNamesAsync() =>
        (await ProductNames.AllInnerTextsAsync()).Select(n => n.Trim()).ToList();

    public async Task<IReadOnlyList<decimal>> GetProductPricesAsync() =>
        (await ProductPrices.AllInnerTextsAsync())
            .Select(p => decimal.Parse(p.Replace("$", "").Trim(), System.Globalization.CultureInfo.InvariantCulture))
            .ToList();

    /// <summary>Runs an action that refreshes the product list and waits for the API call to finish.</summary>
    private async Task WaitForProductsReload(Func<Task> action)
    {
        await page.RunAndWaitForResponseAsync(action,
            r => r.Url.Contains("/products") && r.Request.Method == "GET");
        await page.WaitForLoadStateAsync(LoadState.NetworkIdle);
    }
}
