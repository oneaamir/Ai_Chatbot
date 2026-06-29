using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Phase0.SimpleAiCall;

public static class Phase0AiCall
{
    public const string DefaultPrompt = "What is AI? Explain it in 3 beginner-friendly sentences.";
    public const string Model = "gpt-4.1-mini";
    public const string ResponsesEndpoint = "https://api.openai.com/v1/responses";

    public static string GetPrompt(string[] args)
    {
        return args.Length > 0
            ? string.Join(" ", args)
            : DefaultPrompt;
    }

    public static string BuildRequestJson(string prompt)
    {
        var requestBody = new OpenAiResponsesRequest(Model, prompt);
        return JsonSerializer.Serialize(requestBody);
    }

    public static StringContent CreateJsonContent(string jsonBody)
    {
        return new StringContent(jsonBody, Encoding.UTF8, "application/json");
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
