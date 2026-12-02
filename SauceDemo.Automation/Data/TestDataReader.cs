using System.Text.Json;

namespace SauceDemo.Automation.Data;

/// <summary>
/// Loads test data sets from JSON files in the Data directory.
/// </summary>
public static class TestDataReader
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    public static IEnumerable<TestCaseData> LoadLoginTestCases()
    {
        var filePath = Path.Combine(AppContext.BaseDirectory, "Data", "login_data.json");
        if (!File.Exists(filePath))
        {
            throw new FileNotFoundException($"Login test data file not found at '{filePath}'.", filePath);
        }

        var json = File.ReadAllText(filePath);
        var cases = JsonSerializer.Deserialize<List<LoginTestCase>>(json, JsonOptions)
                    ?? throw new InvalidOperationException("Failed to deserialize login_data.json.");

        foreach (var testCase in cases)
        {
            yield return new TestCaseData(testCase)
                .SetName($"LoginDataDriven_{testCase.CaseName}");
        }
    }
}
