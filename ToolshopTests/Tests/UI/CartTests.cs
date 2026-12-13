using System.Globalization;
using NUnit.Framework;
using ToolshopTests.Pages;
using ToolshopTests.Support;

namespace ToolshopTests.Tests.UI;

[TestFixture, Category("UI")]
public class CartTests : UiTestBase
{
    private const string Product = "Combination Pliers";

    private async Task<ProductPage> OpenProduct()
    {
        var home = new HomePage(Page);
        await home.OpenAsync();
        await home.OpenProductAsync(Product);
        var product = new ProductPage(Page);
        await Expect(product.Name).ToHaveTextAsync(Product);
        return product;
    }

    [Test]
    public async Task AddToCart_UpdatesCartBadgeAndShowsConfirmation()
    {
        var product = await OpenProduct();
        await product.IncreaseQuantityAsync(2);
        await Expect(product.Quantity).ToHaveValueAsync("3");

        await product.AddToCartAsync();

        await Expect(product.Toast).ToContainTextAsync("added to shopping cart");
        await Expect(product.CartQuantity).ToHaveTextAsync("3");
    }

    [Test]
    public async Task Cart_LineTotalEqualsUnitPriceTimesQuantity()
    {
        var product = await OpenProduct();
        var unitPrice = Money(await product.UnitPrice.InnerTextAsync());
        await product.IncreaseQuantityAsync(1);
        await product.AddToCartAsync();
        await Expect(product.CartQuantity).ToHaveTextAsync("2");

        await product.OpenCartAsync();
        var cart = new CartPage(Page);

        await Expect(cart.ProductTitles.First).ToContainTextAsync(Product);
        Assert.That(Money(await cart.LinePrices.First.InnerTextAsync()), Is.EqualTo(unitPrice * 2));
        Assert.That(Money(await cart.CartTotal.InnerTextAsync()), Is.EqualTo(unitPrice * 2));
    }

    [Test]
    public async Task RemovingTheOnlyItem_EmptiesTheCart()
    {
        var product = await OpenProduct();
        await product.AddToCartAsync();
        await Expect(product.CartQuantity).ToHaveTextAsync("1");
        await product.OpenCartAsync();
        var cart = new CartPage(Page);
        await Expect(cart.ProductTitles).ToHaveCountAsync(1);

        await cart.RemoveFirstItemAsync();

        await Expect(cart.ProductTitles).ToHaveCountAsync(0);
    }

    private static decimal Money(string text) =>
        decimal.Parse(text.Replace("$", "").Trim(), CultureInfo.InvariantCulture);
}
