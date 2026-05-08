using FluentAssertions;
using Microsoft.Playwright;
using NUnit.Framework;
using SDETAssignment.Pages;
using SDETAssignment.Utilities;

namespace SDETAssignment.Tests;

public class LoginTests : BaseTest
{
    [Test]
    public async Task Valid_Login_Should_Succeed()
    {
        // Arrange
        var loginPage = new LoginPage(Page);

        // Act
        await loginPage.Login("Rutuja", "Rutuja4545");

        // Assert
        await Page.WaitForLoadStateAsync(LoadState.NetworkIdle);

        Page.Url.Should().Contain("account");
    }

    [Test]
    public async Task Invalid_Login_Should_Show_Error()
    {
        // Arrange
        var loginPage = new LoginPage(Page);

        // Act
        await loginPage.Login("wronguser", "wrongpassword");

        // Assert
        var errorMessage = await loginPage.GetErrorMessage();

        errorMessage.Should().Contain("Error");
    }

    [Test]
    public async Task Empty_Username_Should_Show_Error()
    {
        // Arrange
        var loginPage = new LoginPage(Page);

        // Act
        await loginPage.Login("", "password");

        // Assert
        var errorMessage = await loginPage.GetErrorMessage();

        errorMessage.Should().NotBeNull();
    }

    [Test]
    public async Task Empty_Password_Should_Show_Error()
    {
        // Arrange
        var loginPage = new LoginPage(Page);

        // Act
        await loginPage.Login("testuser", "");

        // Assert
        var errorMessage = await loginPage.GetErrorMessage();

        errorMessage.Should().NotBeNull();
    }

    [Test]
    public async Task Empty_Credentials_Should_Show_Error()
    {
        // Arrange
        var loginPage = new LoginPage(Page);

        // Act
        await loginPage.Login("", "");

        // Assert
        var errorMessage = await loginPage.GetErrorMessage();

        errorMessage.Should().NotBeNull();
    }
}
