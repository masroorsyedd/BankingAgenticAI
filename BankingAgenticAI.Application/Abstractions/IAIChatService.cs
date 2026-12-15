
namespace BankingAgenticAI.Application.Abstractions;

public interface IAIChatService
{
    Task<string> GetResponseAsync(string message, CancellationToken cancellationToken = default);
}
