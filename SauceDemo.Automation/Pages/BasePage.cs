using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SauceDemo.Automation.Config;

namespace SauceDemo.Automation.Pages;

/// <summary>
/// Base Page Object providing shared WebDriver, explicit wait, and element interaction wrappers.
/// </summary>
public abstract class BasePage
{
    protected readonly IWebDriver Driver;
    protected readonly WebDriverWait Wait;

    protected BasePage(IWebDriver driver, int? timeoutSeconds = null)
    {
        Driver = driver ?? throw new ArgumentNullException(nameof(driver));
        var effectiveTimeout = timeoutSeconds ?? ConfigReader.Settings.TimeoutSeconds;
        Wait = new WebDriverWait(driver, TimeSpan.FromSeconds(effectiveTimeout))
        {
            PollingInterval = TimeSpan.FromMilliseconds(200)
        };
        Wait.IgnoreExceptionTypes(typeof(NoSuchElementException), typeof(StaleElementReferenceException));
    }

    /// <summary>
    /// Waits explicitly until an element is present and visible, then returns it.
    /// </summary>
    protected IWebElement FindElement(By locator)
    {
        return Wait.Until(driver =>
        {
            var elements = driver.FindElements(locator);
            if (elements.Count == 0)
            {
                return null;
            }

            var element = elements[0];
            return element.Displayed ? element : null;
        })!;
    }

    /// <summary>
    /// Waits explicitly until all matching elements are present and returns them.
    /// </summary>
    protected IReadOnlyCollection<IWebElement> FindElements(By locator)
    {
        return Wait.Until(driver =>
        {
            var elements = driver.FindElements(locator);
            return elements.Count > 0 ? elements : null;
        })!;
    }

    /// <summary>
    /// Waits explicitly until an element is visible and enabled, then clicks it.
    /// </summary>
    protected void Click(By locator)
    {
        var element = Wait.Until(driver =>
        {
            var elements = driver.FindElements(locator);
            if (elements.Count == 0)
            {
                return null;
            }

            var target = elements[0];
            return target.Displayed && target.Enabled ? target : null;
        })!;

        element.Click();
    }

    /// <summary>
    /// Clears existing input and types the specified text after waiting for visibility.
    /// </summary>
    protected void SendKeys(By locator, string text)
    {
        var element = FindElement(locator);
        element.Clear();
        if (!string.IsNullOrEmpty(text))
        {
            element.SendKeys(text);
        }
    }

    /// <summary>
    /// Waits for element visibility and returns its trimmed text.
    /// </summary>
    protected string GetText(By locator)
    {
        return FindElement(locator).Text.Trim();
    }

    /// <summary>
    /// Checks whether an element becomes displayed within the explicit wait timeout.
    /// </summary>
    protected bool IsElementDisplayed(By locator)
    {
        try
        {
            return FindElement(locator).Displayed;
        }
        catch (WebDriverTimeoutException)
        {
            return false;
        }
    }

    /// <summary>
    /// Waits explicitly until the current browser URL contains the expected fragment.
    /// </summary>
    protected void WaitForUrlContains(string urlFragment)
    {
        Wait.Until(driver => driver.Url.Contains(urlFragment, StringComparison.OrdinalIgnoreCase));
    }

    public string CurrentUrl => Driver.Url;

    public string PageTitle => Driver.Title;
}
