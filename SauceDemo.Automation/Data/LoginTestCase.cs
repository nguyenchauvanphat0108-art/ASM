namespace SauceDemo.Automation.Data;

/// <summary>
/// Represents a single data-driven login test case loaded from JSON.
/// </summary>
public class LoginTestCase
{
    public string CaseName { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public bool ExpectedSuccess { get; set; }
    public string ExpectedError { get; set; } = string.Empty;

    public override string ToString() => $"{Category}: {CaseName}";
}
