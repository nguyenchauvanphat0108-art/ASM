using OpenQA.Selenium;

namespace SauceDemo.Automation.Pages;

/// <summary>
/// Page Object representing the SauceDemo shopping cart page.
/// </summary>
public class CartPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _cartItemNames = By.CssSelector("[data-test='inventory-item-name']");
    private readonly By _checkoutButton = By.Id("checkout");
    private readonly By _continueShoppingButton = By.Id("continue-shopping");

    public CartPage(IWebDriver driver, int timeoutSeconds = 15) : base(driver, timeoutSeconds)
    {
    }

    public bool IsLoaded()
    {
        WaitForUrlContains("/cart.html");
        return IsElementDisplayed(_pageTitle);
    }

    public string GetHeaderTitle()
    {
        return GetText(_pageTitle);
    }

    public IReadOnlyList<string> GetCartItemNames()
    {
        return FindElements(_cartItemNames)
            .Select(item => item.Text.Trim())
            .ToList();
    }

    public bool ContainsItem(string itemName)
    {
        return GetCartItemNames().Contains(itemName, StringComparer.OrdinalIgnoreCase);
    }

    public CheckoutPage ProceedToCheckout()
    {
        Click(_checkoutButton);
        return new CheckoutPage(Driver);
    }

    public InventoryPage ContinueShopping()
    {
        Click(_continueShoppingButton);
        return new InventoryPage(Driver);
    }
}
