using SauceDemo.Automation.Utils;

namespace SauceDemo.Automation.Tests;

[TestFixture]
public class SmokeTests : BaseTest
{
    [Test]
    public void OpenSauceDemo_ShouldDisplaySwagLabsTitle()
    {
        TestLogger.Step("Verifying SauceDemo page title equals 'Swag Labs'.");
        Assert.That(LoginPage.PageTitle, Is.EqualTo("Wrong Title For CI Demo"));
    }
}
