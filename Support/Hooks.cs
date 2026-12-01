using Microsoft.Playwright;
using Reqnroll;

namespace TricentisTests.Support;

/// <summary>
/// One browser per test run, one fresh browser context per scenario.
/// Records a Playwright trace and keeps it, plus a screenshot, when the scenario fails.
/// </summary>
[Binding]
public sealed class Hooks
{
    private static readonly string ArtifactsDir = Path.Combine(AppContext.BaseDirectory, "test-artifacts");

    private static IPlaywright? _playwright;
    private static IBrowser? _browser;

    private readonly ScenarioState _state;
    private readonly ScenarioContext _scenario;
    private IBrowserContext? _context;

    public Hooks(ScenarioState state, ScenarioContext scenario)
    {
        _state = state;
        _scenario = scenario;
    }

    [BeforeTestRun]
    public static async Task StartBrowserAsync()
    {
        _playwright = await Playwright.CreateAsync();
        var options = new BrowserTypeLaunchOptions { Headless = TestConfig.Headless };
        _browser = TestConfig.Browser switch
        {
            "firefox" => await _playwright.Firefox.LaunchAsync(options),
            "webkit" => await _playwright.Webkit.LaunchAsync(options),
            "chromium" => await _playwright.Chromium.LaunchAsync(options),
            var channel => await _playwright.Chromium.LaunchAsync(new() { Headless = TestConfig.Headless, Channel = channel }),
        };
    }

    [AfterTestRun]
    public static async Task StopBrowserAsync()
    {
        if (_browser is not null)
        {
            await _browser.CloseAsync();
        }
        _playwright?.Dispose();
    }

    [BeforeScenario]
    public async Task OpenContextAsync()
    {
        _context = await _browser!.NewContextAsync(new()
        {
            BaseURL = TestConfig.BaseUrl,
            ViewportSize = new ViewportSize { Width = 1366, Height = 900 },
            IgnoreHTTPSErrors = true,
        });
        _context.SetDefaultTimeout(TestConfig.ActionTimeoutMs);
        _context.SetDefaultNavigationTimeout(TestConfig.NavigationTimeoutMs);
        Assertions.SetDefaultExpectTimeout(TestConfig.ExpectTimeoutMs);

        if (TestConfig.TraceMode != "off")
        {
            await _context.Tracing.StartAsync(new()
            {
                Title = _scenario.ScenarioInfo.Title,
                Screenshots = true,
                Snapshots = true,
                Sources = true,
            });
        }

        var page = await _context.NewPageAsync();
        // Auto-accept JS alerts and remember what they said.
        page.Dialog += async (_, dialog) =>
        {
            _state.Alerts.Add(dialog.Message.Trim());
            await dialog.AcceptAsync();
        };
        _state.Page = page;
    }

    [AfterScenario]
    public async Task CloseContextAsync()
    {
        if (_context is null)
        {
            return;
        }

        var failed = _scenario.TestError is not null;
        var safeName = string.Concat(_scenario.ScenarioInfo.Title.Split(Path.GetInvalidFileNameChars()));

        if (TestConfig.TraceMode != "off")
        {
            var keep = TestConfig.TraceMode == "on" || failed;
            await _context.Tracing.StopAsync(new()
            {
                Path = keep ? Path.Combine(ArtifactsDir, "traces", $"{safeName}.zip") : null,
            });
        }

        if (failed && !_state.Page.IsClosed)
        {
            var shot = Path.Combine(ArtifactsDir, "screenshots", $"{safeName}.png");
            Directory.CreateDirectory(Path.GetDirectoryName(shot)!);
            await _state.Page.ScreenshotAsync(new() { Path = shot, FullPage = true });
            NUnit.Framework.TestContext.AddTestAttachment(shot);
        }

        await _context.CloseAsync();
    }
}
