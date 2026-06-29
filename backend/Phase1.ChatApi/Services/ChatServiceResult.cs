namespace Phase1.ChatApi.Services;

public sealed record ChatServiceResult(
    bool IsSuccess,
    string ResponseText,
    string ErrorMessage,
    ChatServiceErrorType ErrorType)
{
    public static ChatServiceResult Success(string responseText)
    {
        return new ChatServiceResult(true, responseText, "", ChatServiceErrorType.None);
    }

    public static ChatServiceResult Failure(string errorMessage, ChatServiceErrorType errorType)
    {
        return new ChatServiceResult(false, "", errorMessage, errorType);
    }
}
