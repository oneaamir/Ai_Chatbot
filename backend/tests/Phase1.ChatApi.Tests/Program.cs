using System.Net;
using System.Text;
using System.Text.Json;
using Microsoft.AspNetCore.Mvc;
using Phase1.ChatApi.Contracts;
using Phase1.ChatApi.Controllers;
using Phase1.ChatApi.Services;

int failed = 0;

Run("service rejects an empty message", async () =>
{
    using ApiKeyScope apiKey = new(null);
    using HttpClient httpClient = new(new FakeOpenAiHandler(HttpStatusCode.OK, """{"output_text":"Unused"}"""));
    OpenAiChatService service = new(httpClient);

    ChatServiceResult result = await service.GetAssistantResponseAsync("   ");

    AssertFalse(result.IsSuccess, "Expected empty message to fail.");
    AssertEqual(ChatServiceErrorType.Validation, result.ErrorType);
    AssertEqual("Message is required.", result.ErrorMessage);
});

Run("service rejects a missing API key", async () =>
{
    using ApiKeyScope apiKey = new(null);
    using HttpClient httpClient = new(new FakeOpenAiHandler(HttpStatusCode.OK, """{"output_text":"Unused"}"""));
    OpenAiChatService service = new(httpClient);

    ChatServiceResult result = await service.GetAssistantResponseAsync("Hello");

    AssertFalse(result.IsSuccess, "Expected missing API key to fail.");
    AssertEqual(ChatServiceErrorType.MissingApiKey, result.ErrorType);
    AssertEqual("Set OPENAI_API_KEY before running the API.", result.ErrorMessage);
});

Run("service sends the OpenAI request and reads output_text", async () =>
{
    using ApiKeyScope apiKey = new("test-api-key");
    FakeOpenAiHandler handler = new(HttpStatusCode.OK, """{"output_text":"An API lets apps talk to each other."}""");
    using HttpClient httpClient = new(handler);
    OpenAiChatService service = new(httpClient);

    ChatServiceResult result = await service.GetAssistantResponseAsync("  Explain APIs simply.  ");

    AssertTrue(result.IsSuccess, "Expected successful OpenAI response.");
    AssertEqual("An API lets apps talk to each other.", result.ResponseText);
    AssertEqual(OpenAiChatService.ResponsesEndpoint, handler.RequestUri);
    AssertEqual("Bearer test-api-key", handler.AuthorizationHeader);

    using JsonDocument document = JsonDocument.Parse(handler.RequestBody);
    AssertEqual(OpenAiChatService.Model, document.RootElement.GetProperty("model").GetString());
    AssertEqual("Explain APIs simply.", document.RootElement.GetProperty("input").GetString());
});

Run("service returns OpenAiFailure for a non-success OpenAI response", async () =>
{
    using ApiKeyScope apiKey = new("test-api-key");
    using HttpClient httpClient = new(new FakeOpenAiHandler(HttpStatusCode.BadRequest, """{"error":"bad request"}"""));
    OpenAiChatService service = new(httpClient);

    ChatServiceResult result = await service.GetAssistantResponseAsync("Hello");

    AssertFalse(result.IsSuccess, "Expected OpenAI failure.");
    AssertEqual(ChatServiceErrorType.OpenAiFailure, result.ErrorType);
    AssertEqual("""{"error":"bad request"}""", result.ErrorMessage);
});

Run("service returns InvalidOpenAiResponse when output_text is missing", async () =>
{
    using ApiKeyScope apiKey = new("test-api-key");
    using HttpClient httpClient = new(new FakeOpenAiHandler(HttpStatusCode.OK, """{"id":"response_123"}"""));
    OpenAiChatService service = new(httpClient);

    ChatServiceResult result = await service.GetAssistantResponseAsync("Hello");

    AssertFalse(result.IsSuccess, "Expected invalid OpenAI response.");
    AssertEqual(ChatServiceErrorType.InvalidOpenAiResponse, result.ErrorType);
});

Run("controller returns 200 with the assistant response", async () =>
{
    ChatController controller = new(new FakeChatService(ChatServiceResult.Success("Hello from the assistant.")));

    IActionResult actionResult = await controller.Post(new ChatRequest("Hello"));

    OkObjectResult ok = AssertType<OkObjectResult>(actionResult);
    ChatResponse response = AssertType<ChatResponse>(ok.Value);
    AssertEqual("Hello from the assistant.", response.Response);
});

Run("controller returns 400 for validation errors", async () =>
{
    ChatController controller = new(new FakeChatService(
        ChatServiceResult.Failure("Message is required.", ChatServiceErrorType.Validation)));

    IActionResult actionResult = await controller.Post(new ChatRequest(""));

    BadRequestObjectResult badRequest = AssertType<BadRequestObjectResult>(actionResult);
    ErrorResponse response = AssertType<ErrorResponse>(badRequest.Value);
    AssertEqual("Message is required.", response.Error);
});

Run("controller returns 500 when the API key is missing", async () =>
{
    ChatController controller = new(new FakeChatService(
        ChatServiceResult.Failure("Set OPENAI_API_KEY before running the API.", ChatServiceErrorType.MissingApiKey)));

    IActionResult actionResult = await controller.Post(new ChatRequest("Hello"));

    ObjectResult problem = AssertType<ObjectResult>(actionResult);
    AssertEqual(500, problem.StatusCode);
});

if (failed == 0)
{
    Console.WriteLine("All Phase 1 tests passed.");
    return;
}

Console.WriteLine($"{failed} Phase 1 test(s) failed.");
Environment.ExitCode = 1;

void Run(string name, Func<Task> test)
{
    try
    {
        test().GetAwaiter().GetResult();
        Console.WriteLine($"PASS: {name}");
    }
    catch (Exception ex)
    {
        failed++;
        Console.WriteLine($"FAIL: {name}");
        Console.WriteLine(ex.Message);
    }
}

static void AssertEqual<T>(T expected, T actual)
{
    if (!EqualityComparer<T>.Default.Equals(expected, actual))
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

static T AssertType<T>(object? value)
{
    if (value is T typedValue)
    {
        return typedValue;
    }

    throw new InvalidOperationException($"Expected type '{typeof(T).Name}', but got '{value?.GetType().Name ?? "null"}'.");
}

public sealed class FakeChatService : IChatService
{
    private readonly ChatServiceResult _result;

    public FakeChatService(ChatServiceResult result)
    {
        _result = result;
    }

    public Task<ChatServiceResult> GetAssistantResponseAsync(string? message)
    {
        return Task.FromResult(_result);
    }
}

public sealed class FakeOpenAiHandler : HttpMessageHandler
{
    private readonly HttpStatusCode _statusCode;
    private readonly string _responseJson;

    public FakeOpenAiHandler(HttpStatusCode statusCode, string responseJson)
    {
        _statusCode = statusCode;
        _responseJson = responseJson;
    }

    public string RequestUri { get; private set; } = "";
    public string AuthorizationHeader { get; private set; } = "";
    public string RequestBody { get; private set; } = "";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        RequestUri = request.RequestUri?.ToString() ?? "";
        AuthorizationHeader = request.Headers.Authorization?.ToString() ?? "";
        RequestBody = request.Content is null
            ? ""
            : await request.Content.ReadAsStringAsync(cancellationToken);

        return new HttpResponseMessage(_statusCode)
        {
            Content = new StringContent(_responseJson, Encoding.UTF8, "application/json")
        };
    }
}

public sealed class ApiKeyScope : IDisposable
{
    private readonly string? _originalValue;

    public ApiKeyScope(string? temporaryValue)
    {
        _originalValue = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        Environment.SetEnvironmentVariable("OPENAI_API_KEY", temporaryValue);
    }

    public void Dispose()
    {
        Environment.SetEnvironmentVariable("OPENAI_API_KEY", _originalValue);
    }
}
