using Microsoft.Playwright;
using Microsoft.Playwright.NUnit;
using NUnit.Framework;
using NUnit.Framework.Interfaces;

namespace ToolshopTests.Support;

/// <summary>
/// Base class for UI tests. Records a Playwright trace for every test and keeps it
/// only when the test fails, so failures can be replayed in the trace viewer.
/// </summary>
public abstract class UiTestBase : PageTest
{
    public override BrowserNewContextOptions ContextOptions() => new()
    {
        BaseURL = Settings.BaseUrl,
        ViewportSize = new() { Width = 1366, Height = 900 },
    };

    [SetUp]
    public async Task StartTracing()
    {
        // The Toolshop app marks elements with data-test, so point GetByTestId at it.
        Playwright.Selectors.SetTestIdAttribute("data-test");
        Page.SetDefaultTimeout(15_000);
        await Context.Tracing.StartAsync(new() { Screenshots = true, Snapshots = true, Sources = true });
    }

    [TearDown]
    public async Task StopTracing()
    {
        var failed = TestContext.CurrentContext.Result.Outcome.Status == TestStatus.Failed;
        var path = failed
            ? Path.Combine(TestContext.CurrentContext.WorkDirectory, "traces", $"{SafeName(TestContext.CurrentContext.Test.Name)}.zip")
            : null;
        await Context.Tracing.StopAsync(new() { Path = path });
        if (path is not null) TestContext.AddTestAttachment(path, "Playwright trace");
    }

    /// <summary>Test names with arguments contain quotes and commas, which artefact uploads reject.</summary>
    private static string SafeName(string name) =>
        System.Text.RegularExpressions.Regex.Replace(name, "[^A-Za-z0-9_.-]+", "_");
}
