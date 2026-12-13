using Microsoft.Playwright;

namespace ToolshopTests.Pages;

/// <summary>A single product's detail page.</summary>
public class ProductPage(IPage page)
{
    public ILocator Name => page.GetByTestId("product-name");
    public ILocator UnitPrice => page.GetByTestId("unit-price");
    public ILocator Quantity => page.GetByTestId("quantity");
    public ILocator CartQuantity => page.GetByTestId("cart-quantity");
    public ILocator Toast => page.GetByRole(AriaRole.Alert);

    public async Task IncreaseQuantityAsync(int times = 1)
    {
        for (var i = 0; i < times; i++) await page.GetByTestId("increase-quantity").ClickAsync();
    }

    public async Task DecreaseQuantityAsync() => await page.GetByTestId("decrease-quantity").ClickAsync();

    public async Task AddToCartAsync() => await page.GetByTestId("add-to-cart").ClickAsync();

    public async Task OpenCartAsync() => await page.GetByTestId("nav-cart").ClickAsync();
}
