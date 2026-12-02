using SauceDemo.Automation.Utils;

namespace SauceDemo.Automation.Tests;

[TestFixture]
public class CartAndCheckoutTests : BaseTest
{
    [Test]
    public void AddProductToCart_ShouldDisplayProductInCart()
    {
        TestLogger.Step("Logging in as standard_user.");
        var inventoryPage = LoginPage.LoginAs("standard_user", "secret_sauce");
        inventoryPage.IsLoaded();

        TestLogger.Step("Adding Sauce Labs Backpack to cart and verifying badge count.");
        inventoryPage.AddBackpackToCart();
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo("1"));

        TestLogger.Step("Opening cart and verifying item presence.");
        var cartPage = inventoryPage.OpenCart();
        Assert.Multiple(() =>
        {
            Assert.That(cartPage.IsLoaded(), Is.True);
            Assert.That(cartPage.GetHeaderTitle(), Is.EqualTo("Your Cart"));
            Assert.That(cartPage.ContainsItem("Sauce Labs Backpack"), Is.True);
        });
    }

    [Test]
    public void CheckoutFlow_WithValidCustomerInfo_ShouldCompleteOrder()
    {
        TestLogger.Step("Logging in and adding product to cart.");
        var inventoryPage = LoginPage.LoginAs("standard_user", "secret_sauce");
        inventoryPage.IsLoaded();

        inventoryPage.AddBackpackToCart();
        var cartPage = inventoryPage.OpenCart();
        cartPage.IsLoaded();

        TestLogger.Step("Proceeding through checkout flow.");
        var checkoutPage = cartPage.ProceedToCheckout();
        checkoutPage.FillCustomerInfo("Nguyen", "Phat", "700000");
        checkoutPage.ContinueToOverview();
        checkoutPage.FinishOrder();

        Assert.Multiple(() =>
        {
            Assert.That(checkoutPage.GetHeaderTitle(), Is.EqualTo("Checkout: Complete!"));
            Assert.That(checkoutPage.GetCompleteHeader(), Is.EqualTo("Thank you for your order!"));
        });
    }
}
