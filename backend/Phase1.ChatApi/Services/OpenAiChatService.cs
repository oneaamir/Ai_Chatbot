using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Phase1.ChatApi.Services;

public sealed class OpenAiChatService : IChatService
{
    public const string Model = "gpt-4.1-mini";
    public const string ResponsesEndpoint = "https://api.openai.com/v1/responses";

    private readonly HttpClient _httpClient;

    public OpenAiChatService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ChatServiceResult> GetAssistantResponseAsync(string? message)
    {
        string cleanMessage = message?.Trim() ?? "";

        if (string.IsNullOrWhiteSpace(cleanMessage))
        {
            return ChatServiceResult.Failure("Message is required.", ChatServiceErrorType.Validation);
        }

        string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "";

        if (string.IsNullOrWhiteSpace(apiKey))
        {
            return ChatServiceResult.Failure(
                "Set OPENAI_API_KEY before running the API.",
                ChatServiceErrorType.MissingApiKey);
        }

        _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

        string jsonBody = BuildRequestJson(cleanMessage);
        using StringContent content = new(jsonBody, Encoding.UTF8, "application/json");
        using HttpResponseMessage openAiResponse = await _httpClient.PostAsync(ResponsesEndpoint, content);
        string responseJson = await openAiResponse.Content.ReadAsStringAsync();

        if (!openAiResponse.IsSuccessStatusCode)
        {
            return ChatServiceResult.Failure(responseJson, ChatServiceErrorType.OpenAiFailure);
        }

        if (!TryReadOutputText(responseJson, out string outputText))
        {
            return ChatServiceResult.Failure(responseJson, ChatServiceErrorType.InvalidOpenAiResponse);
        }

        return ChatServiceResult.Success(outputText);
    }

    public static string BuildRequestJson(string message)
    {
        var requestBody = new OpenAiResponsesRequest(Model, message);
        return JsonSerializer.Serialize(requestBody);
    }

    public static bool TryReadOutputText(string responseJson, out string outputText)
    {
        outputText = "";

        try
        {
            using JsonDocument document = JsonDocument.Parse(responseJson);

            if (!document.RootElement.TryGetProperty("output_text", out JsonElement outputTextElement))
            {
                return false;
            }

            outputText = outputTextElement.GetString() ?? "";
            return !string.IsNullOrWhiteSpace(outputText);
        }
        catch (JsonException)
        {
            return false;
        }
    }
}

public sealed record OpenAiResponsesRequest(
    [property: JsonPropertyName("model")] string Model,
    [property: JsonPropertyName("input")] string Input);
