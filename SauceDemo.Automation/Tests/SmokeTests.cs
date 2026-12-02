namespace SauceDemo.Automation.Tests;

[TestFixture]
public class SmokeTests : BaseTest
{
    [Test]
    public void OpenSauceDemo_ShouldDisplaySwagLabsTitle()
    {
        Assert.That(LoginPage.PageTitle, Is.EqualTo("Swag Labs"));
    }
}
