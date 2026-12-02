namespace SauceDemo.Automation.Utils;

/// <summary>
/// Thread-safe test progress logger writing to NUnit TestContext Progress and Output streams.
/// </summary>
public static class TestLogger
{
    public static void Info(string message)
    {
        Write("INFO", message);
    }

    public static void Step(string stepDescription)
    {
        Write("STEP", stepDescription);
    }

    public static void Error(string message)
    {
        Write("ERROR", message);
    }

    private static void Write(string level, string message)
    {
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss.fff");
        var threadId = Environment.CurrentManagedThreadId;
        var testName = TestContext.CurrentContext.Test.Name;
        var formatted = $"[{timestamp}] [{level}] [T{threadId}] [{testName}] {message}";

        TestContext.Progress.WriteLine(formatted);
        TestContext.Out.WriteLine(formatted);
    }
}
