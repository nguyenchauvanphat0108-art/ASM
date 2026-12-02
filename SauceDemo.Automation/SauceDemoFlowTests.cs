using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Automation;

[TestFixture]
public class SauceDemoFlowTests
{
    private IWebDriver _driver = null!;
    private WebDriverWait _wait = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--incognito");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");
        options.AddUserProfilePreference("credentials_enable_service", false);
        options.AddUserProfilePreference("profile.password_manager_enabled", false);

        _driver = new ChromeDriver(options);
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(15));
        _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
    }

    private IWebElement WaitForVisible(By locator)
    {
        return _wait.Until(driver =>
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

    private IWebElement WaitForClickable(By locator)
    {
        return _wait.Until(driver =>
        {
            var elements = driver.FindElements(locator);
            if (elements.Count == 0)
            {
                return null;
            }

            var element = elements[0];
            return element.Displayed && element.Enabled ? element : null;
        })!;
    }

    private void Login(string username, string password)
    {
        var usernameInput = WaitForVisible(By.Id("user-name"));
        usernameInput.Clear();
        usernameInput.SendKeys(username);

        var passwordInput = WaitForVisible(By.Id("password"));
        passwordInput.Clear();
        passwordInput.SendKeys(password);

        WaitForClickable(By.Id("login-button")).Click();
    }

    [Test]
    public void Login_WithStandardUser_ShouldNavigateToInventoryPage()
    {
        Login("standard_user", "secret_sauce");

        _wait.Until(driver => driver.Url.Contains("/inventory.html"));
        var pageTitle = WaitForVisible(By.CssSelector("[data-test='title']"));
        var inventoryList = WaitForVisible(By.CssSelector("[data-test='inventory-list']"));

        Assert.Multiple(() =>
        {
            Assert.That(_driver.Url, Does.Contain("/inventory.html"));
            Assert.That(pageTitle.Text, Is.EqualTo("Products"));
            Assert.That(inventoryList.Displayed, Is.True);
        });
    }

    [Test]
    public void AddProductToCart_ShouldDisplayProductInCart()
    {
        Login("standard_user", "secret_sauce");
        _wait.Until(driver => driver.Url.Contains("/inventory.html"));

        WaitForClickable(By.Id("add-to-cart-sauce-labs-backpack")).Click();

        var cartBadge = WaitForVisible(By.CssSelector("[data-test='shopping-cart-badge']"));
        Assert.That(cartBadge.Text, Is.EqualTo("1"));

        WaitForClickable(By.CssSelector("[data-test='shopping-cart-link']")).Click();
        _wait.Until(driver => driver.Url.Contains("/cart.html"));

        var cartTitle = WaitForVisible(By.CssSelector("[data-test='title']"));
        var cartItemName = WaitForVisible(By.CssSelector("[data-test='inventory-item-name']"));

        Assert.Multiple(() =>
        {
            Assert.That(cartTitle.Text, Is.EqualTo("Your Cart"));
            Assert.That(cartItemName.Text, Is.EqualTo("Sauce Labs Backpack"));
        });
    }

    [Test]
    public void Login_WithPerformanceGlitchUserAndInvalidUser_ShouldHandleDelaysAndErrorsExplicitly()
    {
        // Verify error banner appears via explicit wait
        Login("locked_out_user", "secret_sauce");
        var errorBanner = WaitForVisible(By.CssSelector("[data-test='error']"));
        Assert.That(errorBanner.Text, Does.Contain("Sorry, this user has been locked out."));

        // Verify delayed transition for performance_glitch_user via explicit wait
        Login("performance_glitch_user", "secret_sauce");
        _wait.Until(driver => driver.Url.Contains("/inventory.html"));
        var inventoryList = WaitForVisible(By.CssSelector("[data-test='inventory-list']"));

        Assert.Multiple(() =>
        {
            Assert.That(_driver.Url, Does.Contain("/inventory.html"));
            Assert.That(inventoryList.Displayed, Is.True);
        });
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}
