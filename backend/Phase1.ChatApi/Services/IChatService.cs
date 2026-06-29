namespace Phase1.ChatApi.Services;

public interface IChatService
{
    Task<ChatServiceResult> GetAssistantResponseAsync(string? message);
}
