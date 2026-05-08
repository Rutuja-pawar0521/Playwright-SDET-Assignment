using Microsoft.Playwright;

namespace SDETAssignment.Pages;

public class LoginPage
{
    private readonly IPage _page;

    public LoginPage(IPage page)
    {
        _page = page;
    }

    // Locators
    private ILocator Username =>
        _page.Locator("#loginFrm_loginname");

    private ILocator Password =>
        _page.Locator("#loginFrm_password");

    private ILocator LoginButton =>
        _page.Locator("button[title='Login']");

    private ILocator ErrorMessage =>
        _page.Locator(".alert-error");

    // Actions
    public async Task Login(string username, string password)
    {
        await Username.FillAsync(username);
        await Password.FillAsync(password);
        await LoginButton.ClickAsync();
    }

    public async Task<string?> GetErrorMessage()
    {
        return await ErrorMessage.TextContentAsync();
    }
}
