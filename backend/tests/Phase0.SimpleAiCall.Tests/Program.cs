using System.Text.Json;
using Phase0.SimpleAiCall;

int failed = 0;

Run("uses the default prompt when no arguments are supplied", () =>
{
    string prompt = Phase0AiCall.GetPrompt([]);

    AssertEqual(Phase0AiCall.DefaultPrompt, prompt);
});

Run("joins command line arguments into one prompt", () =>
{
    string prompt = Phase0AiCall.GetPrompt(["Explain", "REST", "API"]);

    AssertEqual("Explain REST API", prompt);
});

Run("builds the OpenAI Responses API request JSON", () =>
{
    string json = Phase0AiCall.BuildRequestJson("Hello AI");

    using JsonDocument document = JsonDocument.Parse(json);
    AssertEqual(Phase0AiCall.Model, document.RootElement.GetProperty("model").GetString());
    AssertEqual("Hello AI", document.RootElement.GetProperty("input").GetString());
});

Run("reads output_text from a successful response", () =>
{
    bool ok = Phase0AiCall.TryReadOutputText("""{"output_text":"AI means artificial intelligence."}""", out string outputText);

    AssertTrue(ok, "Expected output_text to be found.");
    AssertEqual("AI means artificial intelligence.", outputText);
});

Run("returns false when output_text is missing", () =>
{
    bool ok = Phase0AiCall.TryReadOutputText("""{"id":"response_123"}""", out string outputText);

    AssertFalse(ok, "Expected missing output_text to return false.");
    AssertEqual("", outputText);
});

Run("returns false when the response is not valid JSON", () =>
{
    bool ok = Phase0AiCall.TryReadOutputText("not json", out string outputText);

    AssertFalse(ok, "Expected invalid JSON to return false.");
    AssertEqual("", outputText);
});

if (failed == 0)
{
    Console.WriteLine("All Phase 0 tests passed.");
    return;
}

Console.WriteLine($"{failed} Phase 0 test(s) failed.");
Environment.ExitCode = 1;

void Run(string name, Action test)
{
    try
    {
        test();
        Console.WriteLine($"PASS: {name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"FAIL: {name}");
        Console.WriteLine(ex.Message);
    }
}

static void AssertEqual(string? expected, string? actual)
{
    if (expected != actual)
    {
        throw new InvalidOperationException($"Expected '{expected}', but got '{actual}'.");
    }
}

static void AssertTrue(bool value, string message)
{
    if (!value)
    {
        throw new InvalidOperationException(message);
    }
}

static void AssertFalse(bool value, string message)
{
    if (value)
    {
        throw new InvalidOperationException(message);
    }
}
