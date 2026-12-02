using OpenQA.Selenium;
using SauceDemo.Automation.Drivers;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

[TestFixture]
public class LoginTests
{
    private IWebDriver _driver = null!;
    private LoginPage _loginPage = null!;

    [SetUp]
    public void SetUp()
    {
        _driver = DriverFactory.CreateChromeDriver();
        _loginPage = new LoginPage(_driver);
        _loginPage.Open("https://www.saucedemo.com/");
    }

    [Test]
    public void Login_WithStandardUser_ShouldNavigateToInventoryPage()
    {
        var inventoryPage = _loginPage.LoginAs("standard_user", "secret_sauce");

        Assert.Multiple(() =>
        {
            Assert.That(inventoryPage.IsLoaded(), Is.True);
            Assert.That(inventoryPage.GetHeaderTitle(), Is.EqualTo("Products"));
        });
    }

    [Test]
    public void Login_WithLockedOutUser_ShouldDisplayErrorMessage()
    {
        _loginPage.AttemptLogin("locked_out_user", "secret_sauce");

        Assert.Multiple(() =>
        {
            Assert.That(_loginPage.IsErrorDisplayed(), Is.True);
            Assert.That(_loginPage.GetErrorMessage(), Does.Contain("Sorry, this user has been locked out."));
        });
    }

    [Test]
    public void Login_WithPerformanceGlitchUser_ShouldWaitAndLoadInventoryPage()
    {
        var inventoryPage = _loginPage.LoginAs("performance_glitch_user", "secret_sauce");

        Assert.Multiple(() =>
        {
            Assert.That(inventoryPage.IsLoaded(), Is.True);
            Assert.That(inventoryPage.CurrentUrl, Does.Contain("/inventory.html"));
        });
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}
