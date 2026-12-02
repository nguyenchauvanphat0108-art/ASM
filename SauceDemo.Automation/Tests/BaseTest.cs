using NUnit.Framework.Interfaces;
using OpenQA.Selenium;
using SauceDemo.Automation.Config;
using SauceDemo.Automation.Drivers;
using SauceDemo.Automation.Pages;
using SauceDemo.Automation.Utils;

namespace SauceDemo.Automation.Tests;

/// <summary>
/// Base test fixture managing thread-safe WebDriver lifecycle, logging, and failure screenshots.
/// </summary>
public abstract class BaseTest
{
    private readonly ThreadLocal<IWebDriver?> _driver = new();
    private readonly ThreadLocal<LoginPage?> _loginPage = new();

    protected IWebDriver Driver =>
        _driver.Value ?? throw new InvalidOperationException("WebDriver is not initialized for the current thread.");

    protected LoginPage LoginPage =>
        _loginPage.Value ?? throw new InvalidOperationException("LoginPage is not initialized for the current thread.");

    protected TestSettings Settings => ConfigReader.Settings;

    [SetUp]
    public virtual void SetUp()
    {
        TestLogger.Info($"Starting browser '{Settings.Browser}' (Headless={Settings.Headless}, Timeout={Settings.TimeoutSeconds}s).");
        _driver.Value = DriverFactory.CreateDriver(Settings);

        var loginPage = new LoginPage(Driver, Settings.TimeoutSeconds);
        _loginPage.Value = loginPage;

        TestLogger.Step($"Navigating to {Settings.BaseUrl}");
        loginPage.Open(Settings.BaseUrl);
    }

    [TearDown]
    public virtual void TearDown()
    {
        var driver = _driver.Value;
        try
        {
            var outcome = TestContext.CurrentContext.Result.Outcome;
            if (outcome.Status == TestStatus.Failed && driver is not null)
            {
                TestLogger.Error($"Test failed: {TestContext.CurrentContext.Result.Message}");
                var screenshotPath = ScreenshotHelper.CaptureFailureScreenshot(
                    driver,
                    TestContext.CurrentContext.Test.Name);

                if (!string.IsNullOrEmpty(screenshotPath) && File.Exists(screenshotPath))
                {
                    TestContext.AddTestAttachment(screenshotPath, "Failure Screenshot");
                    TestLogger.Info($"Saved failure screenshot to: {screenshotPath}");
                }
            }
            else
            {
                TestLogger.Info($"Test finished with status: {outcome.Status}");
            }
        }
        finally
        {
            if (driver is not null)
            {
                driver.Quit();
                driver.Dispose();
                _driver.Value = null;
            }

            _loginPage.Value = null;
        }
    }

    [OneTimeTearDown]
    public void OneTimeTearDown()
    {
        _driver.Dispose();
        _loginPage.Dispose();
    }
}
