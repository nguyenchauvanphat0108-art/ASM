using OpenQA.Selenium;

namespace SauceDemo.Automation.Pages;

/// <summary>
/// Page Object representing the SauceDemo products inventory page.
/// </summary>
public class InventoryPage : BasePage
{
    private readonly By _pageTitle = By.CssSelector("[data-test='title']");
    private readonly By _inventoryList = By.CssSelector("[data-test='inventory-list']");
    private readonly By _addBackpackButton = By.Id("add-to-cart-sauce-labs-backpack");
    private readonly By _addBikeLightButton = By.Id("add-to-cart-sauce-labs-bike-light");
    private readonly By _cartBadge = By.CssSelector("[data-test='shopping-cart-badge']");
    private readonly By _cartLink = By.CssSelector("[data-test='shopping-cart-link']");

    public InventoryPage(IWebDriver driver, int timeoutSeconds = 15) : base(driver, timeoutSeconds)
    {
    }

    public bool IsLoaded()
    {
        WaitForUrlContains("/inventory.html");
        return IsElementDisplayed(_inventoryList);
    }

    public string GetHeaderTitle()
    {
        return GetText(_pageTitle);
    }

    public void AddBackpackToCart()
    {
        Click(_addBackpackButton);
    }

    public void AddBikeLightToCart()
    {
        Click(_addBikeLightButton);
    }

    public string GetCartBadgeCount()
    {
        return GetText(_cartBadge);
    }

    public CartPage OpenCart()
    {
        Click(_cartLink);
        return new CartPage(Driver);
    }
}
