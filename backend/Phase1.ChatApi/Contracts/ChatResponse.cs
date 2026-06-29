using System.Text.Json.Serialization;

namespace Phase1.ChatApi.Contracts;

public sealed record ChatResponse(
    [property: JsonPropertyName("response")] string Response);
