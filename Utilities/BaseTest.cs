using Microsoft.Playwright;
using NUnit.Framework;

namespace SDETAssignment.Utilities;

public class BaseTest
{
    protected IPage Page;
    private IBrowser browser;
    private IPlaywright playwright;

    [SetUp]
    public async Task Setup()
    {
        playwright = await Playwright.CreateAsync();

        browser = await playwright.Chromium.LaunchAsync(
            new BrowserTypeLaunchOptions
            {
                Headless = false
            });

        // var context = await browser.NewContextAsync();
        var context = await browser.NewContextAsync(
    new BrowserNewContextOptions
    {
        RecordVideoDir = "Reports/"
    });

        Page = await context.NewPageAsync();

        await Page.GotoAsync(
            "https://automationteststore.com/index.php?rt=account/login");
    }

    [TearDown]
    public async Task TearDown()
    {
        await browser.CloseAsync();
        playwright.Dispose();
    }
}
