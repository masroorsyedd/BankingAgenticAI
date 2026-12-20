
using BankingAgenticAI.Application.Abstractions;
using BankingAgenticAI.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BankingAgenticAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class AIChatController : ControllerBase
{
    private readonly IAIChatService _aiChatService;

    public AIChatController(IAIChatService aiChatService)
    {
        _aiChatService = aiChatService;
    }

    [HttpPost("chat")]
    public async Task<IActionResult> Chat([FromBody] ChatRequest request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Message))
        {
            return BadRequest("Message is required.");
        }

        var conversationId = request.ConversationId ?? Guid.NewGuid();

        var response = await _aiChatService.GetResponseAsync(
            request.Message,
            conversationId,
            cancellationToken);

        return Ok(new
        {
            success = true,
            conversationId,
            response
        });
    }
}
