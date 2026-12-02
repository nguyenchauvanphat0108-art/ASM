using OpenQA.Selenium;

namespace SauceDemo.Automation.Utils;

/// <summary>
/// Captures WebDriver screenshots on test failures and saves them under TestResults/Screenshots.
/// </summary>
public static class ScreenshotHelper
{
    public static string? CaptureFailureScreenshot(IWebDriver driver, string testName)
    {
        if (driver is not ITakesScreenshot screenshotTaker)
        {
            return null;
        }

        var screenshotsDir = ResolveScreenshotsDirectory();
        Directory.CreateDirectory(screenshotsDir);

        var safeTestName = SanitizeFileName(testName);
        var timestamp = DateTime.Now.ToString("yyyyMMdd_HHmmss_fff");
        var filePath = Path.Combine(screenshotsDir, $"{safeTestName}_{timestamp}.png");

        var screenshot = screenshotTaker.GetScreenshot();
        screenshot.SaveAsFile(filePath);
        return filePath;
    }

    private static string ResolveScreenshotsDirectory()
    {
        var dir = new DirectoryInfo(AppContext.BaseDirectory);
        while (dir is not null)
        {
            if (dir.GetFiles("*.csproj").Length > 0)
            {
                return Path.Combine(dir.FullName, "TestResults", "Screenshots");
            }

            dir = dir.Parent;
        }

        return Path.Combine(AppContext.BaseDirectory, "TestResults", "Screenshots");
    }

    private static string SanitizeFileName(string name)
    {
        var invalidChars = Path.GetInvalidFileNameChars();
        var cleaned = new string(name.Select(c => invalidChars.Contains(c) ? '_' : c).ToArray());
        return cleaned.Length > 80 ? cleaned[..80] : cleaned;
    }
}
