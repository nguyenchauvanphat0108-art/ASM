namespace SauceDemo.Automation.Tests;

[TestFixture]
public class CartAndCheckoutTests : BaseTest
{
    [Test]
    public void AddProductToCart_ShouldDisplayProductInCart()
    {
        var inventoryPage = LoginPage.LoginAs("standard_user", "secret_sauce");
        inventoryPage.IsLoaded();

        inventoryPage.AddBackpackToCart();
        Assert.That(inventoryPage.GetCartBadgeCount(), Is.EqualTo("1"));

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
        var inventoryPage = LoginPage.LoginAs("standard_user", "secret_sauce");
        inventoryPage.IsLoaded();

        inventoryPage.AddBackpackToCart();
        var cartPage = inventoryPage.OpenCart();
        cartPage.IsLoaded();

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
