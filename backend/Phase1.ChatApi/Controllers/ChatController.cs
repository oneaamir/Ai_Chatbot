using Microsoft.AspNetCore.Mvc;
using Phase1.ChatApi.Contracts;
using Phase1.ChatApi.Services;

namespace Phase1.ChatApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public sealed class ChatController : ControllerBase
{
    private readonly IChatService _chatService;

    public ChatController(IChatService chatService)
    {
        _chatService = chatService;
    }

    [HttpPost]
    public async Task<IActionResult> Post(ChatRequest request)
    {
        ChatServiceResult result = await _chatService.GetAssistantResponseAsync(request.Message);

        if (result.IsSuccess)
        {
            return Ok(new ChatResponse(result.ResponseText));
        }

        if (result.ErrorType == ChatServiceErrorType.Validation)
        {
            return BadRequest(new ErrorResponse(result.ErrorMessage));
        }

        if (result.ErrorType == ChatServiceErrorType.MissingApiKey)
        {
            return Problem(
                title: "Missing API key",
                detail: result.ErrorMessage,
                statusCode: StatusCodes.Status500InternalServerError);
        }

        return Problem(
            title: result.ErrorType == ChatServiceErrorType.OpenAiFailure
                ? "OpenAI API request failed"
                : "OpenAI API response was not understood",
            detail: result.ErrorMessage,
            statusCode: StatusCodes.Status502BadGateway);
    }
}
