using System.Text.Json.Serialization;

namespace Phase1.ChatApi.Contracts;

public sealed record ChatRequest(
    [property: JsonPropertyName("message")] string? Message);
