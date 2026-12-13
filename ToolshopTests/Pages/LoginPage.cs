using Microsoft.Playwright;

namespace ToolshopTests.Pages;

public class LoginPage(IPage page)
{
    public ILocator Error => page.GetByTestId("login-error");
    public ILocator EmailError => page.GetByTestId("email-error");
    public ILocator PasswordError => page.GetByTestId("password-error");
    public ILocator UserMenu => page.GetByTestId("nav-menu");

    public async Task OpenAsync() => await page.GotoAsync("/auth/login");

    public async Task LoginAsync(string email, string password)
    {
        await page.GetByTestId("email").FillAsync(email);
        await page.GetByTestId("password").FillAsync(password);
        await page.GetByTestId("login-submit").ClickAsync();
    }
}
