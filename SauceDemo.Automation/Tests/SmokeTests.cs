using OpenQA.Selenium;
using SauceDemo.Automation.Drivers;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

[TestFixture]
public class SmokeTests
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
    public void OpenSauceDemo_ShouldDisplaySwagLabsTitle()
    {
        Assert.That(_loginPage.PageTitle, Is.EqualTo("Swag Labs"));
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}
