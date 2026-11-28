using Microsoft.Playwright;
using Reqnroll;

namespace TSQR.E2E.Support;

[Binding]
public sealed class Hooks(ScenarioContext scenarioContext, ScenarioState state)
{
    private static IPlaywright? playwright;
    private static IBrowser? browser;

    private IBrowserContext? browserContext;

    [BeforeTestRun]
    public static async Task StartPlaywright()
    {
        var exitCode = Microsoft.Playwright.Program.Main(["install", "chromium"]);
        if (exitCode != 0)
        {
            throw new InvalidOperationException($"Playwright browser install failed with exit code {exitCode}.");
        }

        playwright = await Playwright.CreateAsync();
    }

    [BeforeScenario]
    public async Task StartScenario()
    {
        state.Api = await playwright!.APIRequest.NewContextAsync(new APIRequestNewContextOptions
        {
            BaseURL = E2EConfig.BaseUrl,
        });

        if (!scenarioContext.ScenarioInfo.Tags.Contains("ui"))
        {
            return;
        }

        browser ??= await playwright.Chromium.LaunchAsync(new BrowserTypeLaunchOptions
        {
            Headless = !E2EConfig.Headed,
        });
        browserContext = await browser.NewContextAsync(new BrowserNewContextOptions
        {
            BaseURL = E2EConfig.UiUrl,
        });
        await browserContext.Tracing.StartAsync(new TracingStartOptions
        {
            Screenshots = true,
            Snapshots = true,
            Sources = false,
        });
        state.Page = await browserContext.NewPageAsync();
    }

    [AfterScenario]
    public async Task EndScenario()
    {
        if (browserContext is not null)
        {
            var options = scenarioContext.TestError is null
                ? new TracingStopOptions()
                : new TracingStopOptions { Path = TracePath(scenarioContext.ScenarioInfo.Title) };
            await browserContext.Tracing.StopAsync(options);
            await browserContext.CloseAsync();
        }

        state.Json?.Dispose();
        if (state.Api is not null)
        {
            await state.Api.DisposeAsync();
        }
    }

    [AfterTestRun]
    public static async Task StopPlaywright()
    {
        if (browser is not null)
        {
            await browser.CloseAsync();
        }

        playwright?.Dispose();
    }

    private static string TracePath(string title)
    {
        var invalid = Path.GetInvalidFileNameChars();
        var name = new string(title.Select(c => invalid.Contains(c) ? '_' : c).ToArray());
        var directory = Path.Combine(Directory.GetCurrentDirectory(), "TestResults", "traces");
        Directory.CreateDirectory(directory);
        return Path.Combine(directory, $"{name}.zip");
    }
}
