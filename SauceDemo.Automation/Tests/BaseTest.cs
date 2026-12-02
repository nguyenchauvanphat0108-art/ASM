using OpenQA.Selenium;
using SauceDemo.Automation.Config;
using SauceDemo.Automation.Drivers;
using SauceDemo.Automation.Pages;

namespace SauceDemo.Automation.Tests;

/// <summary>
/// Base test fixture managing thread-safe WebDriver lifecycle and configuration access.
/// </summary>
public abstract class BaseTest
{
    private readonly ThreadLocal<IWebDriver?> _driver = new();

    protected IWebDriver Driver =>
        _driver.Value ?? throw new InvalidOperationException("WebDriver is not initialized for the current thread.");

    protected TestSettings Settings => ConfigReader.Settings;

    protected LoginPage LoginPage { get; private set; } = null!;

    [SetUp]
    public virtual void SetUp()
    {
        _driver.Value = DriverFactory.CreateDriver(Settings);
        LoginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        LoginPage.Open(Settings.BaseUrl);
    }

    [TearDown]
    public virtual void TearDown()
    {
        var driver = _driver.Value;
        if (driver is not null)
        {
            driver.Quit();
            driver.Dispose();
            _driver.Value = null;
        }
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _driver.Dispose();
    }
}
