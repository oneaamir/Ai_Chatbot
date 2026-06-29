namespace Phase1.ChatApi.Services;

public enum ChatServiceErrorType
{
    None,
    Validation,
    MissingApiKey,
    OpenAiFailure,
    InvalidOpenAiResponse
}
