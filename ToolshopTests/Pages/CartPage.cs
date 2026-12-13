using Microsoft.Playwright;

namespace ToolshopTests.Pages;

/// <summary>Step 1 of checkout: the cart.</summary>
public class CartPage(IPage page)
{
    public ILocator ProductTitles => page.GetByTestId("product-title");
    public ILocator Quantities => page.GetByTestId("product-quantity");
    public ILocator LinePrices => page.GetByTestId("line-price");
    public ILocator CartTotal => page.GetByTestId("cart-total");

    public async Task RemoveFirstItemAsync() =>
        await page.Locator(".btn-danger").First.ClickAsync();
}
