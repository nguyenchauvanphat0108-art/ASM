using Microsoft.Extensions.Configuration;

namespace SauceDemo.Automation.Config;

/// <summary>
/// Reads configuration from appsettings.json and allows overrides via environment variables.
/// </summary>
public static class ConfigReader
{
    private static readonly Lazy<TestSettings> CachedSettings = new(LoadSettings);

    public static TestSettings Settings => CachedSettings.Value;

    private static TestSettings LoadSettings()
    {
        var basePath = AppContext.BaseDirectory;
        var configuration = new ConfigurationBuilder()
            .SetBasePath(basePath)
            .AddJsonFile("appsettings.json", optional: false, reloadOnChange: false)
            .Build();

        var settings = configuration.Get<TestSettings>() ?? new TestSettings();

        ApplyEnvironmentOverrides(settings);
        return settings;
    }

    private static void ApplyEnvironmentOverrides(TestSettings settings)
    {
        var baseUrl = Environment.GetEnvironmentVariable("BaseUrl");
        if (!string.IsNullOrWhiteSpace(baseUrl))
        {
            settings.BaseUrl = baseUrl;
        }

        var browser = Environment.GetEnvironmentVariable("Browser");
        if (!string.IsNullOrWhiteSpace(browser))
        {
            settings.Browser = browser;
        }

        var headless = Environment.GetEnvironmentVariable("Headless");
        if (bool.TryParse(headless, out var isHeadless))
        {
            settings.Headless = isHeadless;
        }

        var timeout = Environment.GetEnvironmentVariable("TimeoutSeconds");
        if (int.TryParse(timeout, out var timeoutSeconds) && timeoutSeconds > 0)
        {
            settings.TimeoutSeconds = timeoutSeconds;
        }

        var windowSize = Environment.GetEnvironmentVariable("WindowSize");
        if (!string.IsNullOrWhiteSpace(windowSize))
        {
            settings.WindowSize = windowSize;
        }
    }
}
