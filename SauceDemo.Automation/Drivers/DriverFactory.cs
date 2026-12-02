using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;

namespace SauceDemo.Automation.Drivers;

/// <summary>
/// Creates configured WebDriver instances.
/// </summary>
public static class DriverFactory
{
    public static IWebDriver CreateChromeDriver(bool headless = true, string windowSize = "1920,1080")
    {
        var options = new ChromeOptions();
        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={windowSize}");
        options.AddArgument("--incognito");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);

        return new ChromeDriver(options);
    }
}
