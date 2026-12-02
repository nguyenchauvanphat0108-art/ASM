using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;

namespace SauceDemo.Automation;

[TestFixture]
public class SmokeTests
{
    private IWebDriver _driver = null!;
    private WebDriverWait _wait = null!;

    [SetUp]
    public void SetUp()
    {
        var options = new ChromeOptions();
        options.AddArgument("--headless=new");
        options.AddArgument("--window-size=1920,1080");
        options.AddArgument("--no-sandbox");
        options.AddArgument("--disable-dev-shm-usage");

        _driver = new ChromeDriver(options);
        _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
    }

    [Test]
    public void OpenSauceDemo_ShouldDisplaySwagLabsTitle()
    {
        _driver.Navigate().GoToUrl("https://www.saucedemo.com/");
        _wait.Until(driver => driver.Title == "Swag Labs");

        Assert.That(_driver.Title, Is.EqualTo("Swag Labs"));
    }

    [TearDown]
    public void TearDown()
    {
        _driver.Quit();
        _driver.Dispose();
    }
}
