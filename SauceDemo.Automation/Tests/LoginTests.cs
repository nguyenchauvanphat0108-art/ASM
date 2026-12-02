using SauceDemo.Automation.Data;
using SauceDemo.Automation.Utils;

namespace SauceDemo.Automation.Tests;

[TestFixture]
public class LoginTests : BaseTest
{
    [TestCaseSource(typeof(TestDataReader), nameof(TestDataReader.LoadLoginTestCases))]
    public void Login_WithDataDrivenCases_ShouldMatchExpectedOutcome(LoginTestCase testCase)
    {
        TestLogger.Step($"Executing case '{testCase.CaseName}' (Category: {testCase.Category}).");

        if (testCase.ExpectedSuccess)
        {
            var inventoryPage = LoginPage.LoginAs(testCase.Username, testCase.Password);

            Assert.Multiple(() =>
            {
                Assert.That(inventoryPage.IsLoaded(), Is.True, $"Expected inventory page to load for {testCase.CaseName}");
                Assert.That(inventoryPage.GetHeaderTitle(), Is.EqualTo("Products"));
            });
        }
        else
        {
            LoginPage.AttemptLogin(testCase.Username, testCase.Password);

            Assert.Multiple(() =>
            {
                Assert.That(LoginPage.IsErrorDisplayed(), Is.True, $"Expected error message for {testCase.CaseName}");
                Assert.That(LoginPage.GetErrorMessage(), Does.Contain(testCase.ExpectedError));
            });
        }
    }
}
