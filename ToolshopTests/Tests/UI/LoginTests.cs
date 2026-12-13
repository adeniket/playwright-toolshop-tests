using Microsoft.Playwright;
using NUnit.Framework;
using ToolshopTests.Pages;
using ToolshopTests.Support;
using ToolshopTests.TestData;

namespace ToolshopTests.Tests.UI;

[TestFixture, Category("UI")]
public class LoginTests : UiTestBase
{
    private LoginPage _login = null!;

    [SetUp]
    public async Task OpenLogin()
    {
        _login = new LoginPage(Page);
        await _login.OpenAsync();
    }

    [Test]
    public async Task ValidCredentials_LogUserIn()
    {
        await _login.LoginAsync(Users.CustomerEmail, Users.CustomerPassword);

        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/account$"));
        await Expect(_login.UserMenu).ToHaveTextAsync(new System.Text.RegularExpressions.Regex(Users.CustomerName));
    }

    [Test]
    public async Task UnknownAccount_ShowsError()
    {
        await _login.LoginAsync(Users.UnknownEmail, "not-the-password");

        await Expect(_login.Error).ToContainTextAsync("Invalid email or password");
        await Expect(Page).ToHaveURLAsync(new System.Text.RegularExpressions.Regex("/auth/login$"));
    }

    [Test]
    public async Task EmptyFields_ShowRequiredMessages()
    {
        await _login.LoginAsync("", "");

        await Expect(_login.EmailError).ToContainTextAsync("required");
        await Expect(_login.PasswordError).ToContainTextAsync("required");
    }

    [Test]
    public async Task InvalidEmailFormat_ShowsValidationMessage()
    {
        await _login.LoginAsync("not-an-email", "whatever");

        await Expect(_login.EmailError).ToBeVisibleAsync();
    }
}
