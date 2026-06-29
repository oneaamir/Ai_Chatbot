using System.Net.Http.Headers;
using Phase0.SimpleAiCall;

string apiKey = Environment.GetEnvironmentVariable("OPENAI_API_KEY") ?? "";

if (string.IsNullOrWhiteSpace(apiKey))
{
    Console.WriteLine("Missing OPENAI_API_KEY.");
    Console.WriteLine("Set it as an environment variable before running this app.");
    return;
}

string prompt = Phase0AiCall.GetPrompt(args);

using HttpClient httpClient = new();
httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", apiKey);

string jsonBody = Phase0AiCall.BuildRequestJson(prompt);
using StringContent content = Phase0AiCall.CreateJsonContent(jsonBody);

Console.WriteLine("Prompt:");
Console.WriteLine(prompt);
Console.WriteLine();
Console.WriteLine("Assistant response:");

using HttpResponseMessage response = await httpClient.PostAsync(Phase0AiCall.ResponsesEndpoint, content);
string responseJson = await response.Content.ReadAsStringAsync();

if (!response.IsSuccessStatusCode)
{
    Console.WriteLine($"OpenAI API request failed with status {(int)response.StatusCode}.");
    Console.WriteLine(responseJson);
    return;
}

if (Phase0AiCall.TryReadOutputText(responseJson, out string outputText))
{
    Console.WriteLine(outputText);
    return;
}

Console.WriteLine("The response did not contain output_text.");
Console.WriteLine(responseJson);
