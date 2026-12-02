using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Edge;
using OpenQA.Selenium.Firefox;
using SauceDemo.Automation.Config;

namespace SauceDemo.Automation.Drivers;

/// <summary>
/// Creates configured WebDriver instances from TestSettings.
/// </summary>
public static class DriverFactory
{
    public static IWebDriver CreateDriver(TestSettings settings)
    {
        return settings.Browser.Trim().ToLowerInvariant() switch
        {
            "chrome" => CreateChromeDriver(settings.Headless, settings.WindowSize),
            "edge" => CreateEdgeDriver(settings.Headless, settings.WindowSize),
            "firefox" => CreateFirefoxDriver(settings.Headless, settings.WindowSize),
            _ => throw new NotSupportedException($"Browser '{settings.Browser}' is not supported.")
        };
    }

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

    private static IWebDriver CreateEdgeDriver(bool headless, string windowSize)
    {
        var options = new EdgeOptions();
        if (headless)
        {
            options.AddArgument("--headless=new");
        }

        options.AddArgument($"--window-size={windowSize}");
        options.AddArgument("--inprivate");
        return new EdgeDriver(options);
    }

    private static IWebDriver CreateFirefoxDriver(bool headless, string windowSize)
    {
        var options = new FirefoxOptions();
        if (headless)
        {
            options.AddArgument("--headless");
        }

        var parts = windowSize.Split(',');
        if (parts.Length == 2 && int.TryParse(parts[0], out var width) && int.TryParse(parts[1], out var height))
        {
            options.AddArgument($"--width={width}");
            options.AddArgument($"--height={height}");
        }

        return new FirefoxDriver(options);
    }
}
