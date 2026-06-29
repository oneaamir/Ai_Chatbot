using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "";

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Missing OPENAI_API_KEY.");
    Console.WriteLine("Set it as an environment variable before running this app.");
    return;
}

string prompt = args.Length > 0
    ? string.Join(" ", args)
    : "What is AI? Explain it in 3 beginner-friendly sentences.";

using HttpClient httpClient = new();
httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

var requestBody = new
{
    model = "gpt-4.1-mini",
    input = prompt
};

string jsonBody = JsonSerializer.Serialize(requestBody);
using StringContent content = new(jsonBody, Encoding.UTF8, "application/json");

Console.WriteLine("Prompt:");
Console.WriteLine(prompt);
Console.WriteLine();
Console.WriteLine("Assistant response:");

using HttpResponseMessage response = await httpClient.PostAsync("https://api.openai.com/v1/responses", content);
string responseJson = await response.Content.ReadAsStringAsync();

if (!response.IsSuccessStatusCode)
{
    Console.WriteLine($"OpenAI API request failed with status {(int)response.StatusCode}.");
    Console.WriteLine(responseJson);
    return;
}

using JsonDocument document = JsonDocument.Parse(responseJson);

if (document.RootElement.TryGetProperty("output_text", out JsonElement outputText))
{
    Console.WriteLine(outputText.GetString());
    return;
}

Console.WriteLine("The response did not contain output_text.");
Console.WriteLine(responseJson);
