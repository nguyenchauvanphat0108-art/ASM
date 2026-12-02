using OpenQA.Selenium;

namespace SauceDemo.Automation.Pages;

/// <summary>
/// Page Object representing the SauceDemo multi-step checkout flow.
/// </summary>
public class CheckoutPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _firstNameInput = By.Id("first-name");
    private readonly By _lastNameInput = By.Id("last-name");
    private readonly By _postalCodeInput = By.Id("postal-code");
    private readonly By _continueButton = By.Id("continue");
    private readonly By _finishButton = By.Id("finish");
    private readonly By _completeHeader = By.CssSelector("[data-test='complete-header']");
    private readonly By _errorMessage = By.CssSelector("[data-test='error']");

    public CheckoutPage(IWebDriver driver, int timeoutSeconds = 15) : base(driver, timeoutSeconds)
    {
    }

    public void FillCustomerInfo(string firstName, string lastName, string postalCode)
    {
        WaitForUrlContains("/checkout-step-one.html");
        SendKeys(_firstNameInput, firstName);
        SendKeys(_lastNameInput, lastName);
        SendKeys(_postalCodeInput, postalCode);
    }

    public void ContinueToOverview()
    {
        Click(_continueButton);
        WaitForUrlContains("/checkout-step-two.html");
    }

    public void FinishOrder()
    {
        Click(_finishButton);
        WaitForUrlContains("/checkout-complete.html");
    }

    public string GetHeaderTitle()
    {
        return GetText(_pageTitle);
    }

    public string GetCompleteHeader()
    {
        return GetText(_completeHeader);
    }

    public string GetErrorMessage()
    {
        return GetText(_errorMessage);
    }
}
