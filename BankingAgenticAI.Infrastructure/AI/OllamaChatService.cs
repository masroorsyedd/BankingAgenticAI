
using BankingAgenticAI.Application.Abstractions;
using Microsoft.Extensions.AI;

namespace BankingAgenticAI.Infrastructure.AI;

public class OllamaChatService : IAIChatService
{
    private readonly IChatClient _chatClient;

    public OllamaChatService(IChatClient chatClient)
    {
        _chatClient = chatClient;
    }

    public async Task<string> GetResponseAsync( string message, CancellationToken cancellationToken = default)
    {
        var response = await _chatClient.GetResponseAsync(message, cancellationToken: cancellationToken);
        return response.Text ?? string.Empty;
    }
}
