namespace SauceDemo.Automation.Config;

/// <summary>
/// Strongly typed test execution settings loaded from appsettings.json and environment variables.
/// </summary>
public class TestSettings
{
    public string BaseUrl { get; set; } = "https://www.saucedemo.com/";
    public string Browser { get; set; } = "Chrome";
    public bool Headless { get; set; } = true;
    public int TimeoutSeconds { get; set; } = 10;
    public string WindowSize { get; set; } = "1920,1080";
}
