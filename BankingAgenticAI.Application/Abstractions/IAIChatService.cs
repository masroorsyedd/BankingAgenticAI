
namespace BankingAgenticAI.Application.Abstractions;

public interface IAIChatService
{
    Task<string> GetResponseAsync(
    string message,
    Guid conversationId,
    CancellationToken cancellationToken = default);
}
