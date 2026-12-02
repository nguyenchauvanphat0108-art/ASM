using OpenQA.Selenium;

namespace SauceDemo.Automation.Pages;

/// <summary>
/// Page Object representing the SauceDemo login page.
/// </summary>
public class LoginPage : BasePage
{
    private readonly By _usernameInput = By.Id("user-name");
    private readonly By _passwordInput = By.Id("password");
    private readonly By _loginButton = By.Id("login-button");
    private readonly By _errorMessage = By.CssSelector("[data-test='error']");

    public LoginPage(IWebDriver driver, int timeoutSeconds = 15) : base(driver, timeoutSeconds)
    {
    }

    public void Open(string baseUrl)
    {
        Driver.Navigate().GoToUrl(baseUrl);
        Wait.Until(driver => driver.Title == "Swag Labs");
    }

    public void EnterUsername(string username)
    {
        SendKeys(_usernameInput, username);
    }

    public void EnterPassword(string password)
    {
        SendKeys(_passwordInput, password);
    }

    public void ClickLogin()
    {
        Click(_loginButton);
    }

    public InventoryPage LoginAs(string username, string password)
    {
        EnterUsername(username);
        EnterPassword(password);
        ClickLogin();
        return new InventoryPage(Driver);
    }

    public void AttemptLogin(string username, string password)
    {
        EnterUsername(username);
        EnterPassword(password);
        ClickLogin();
    }

    public bool IsErrorDisplayed()
    {
        return IsElementDisplayed(_errorMessage);
    }

    public string GetErrorMessage()
    {
        return GetText(_errorMessage);
    }
}
