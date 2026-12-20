
using System.Collections.Concurrent;
using Microsoft.Extensions.AI;

namespace BankingAgenticAI.Infrastructure.AI;

public class ConversationMemoryService
{
    private readonly ConcurrentDictionary<Guid, List<ChatMessage>>
        _conversations = new();

    public List<ChatMessage> GetHistory(Guid conversationId)
    {
        var history = _conversations.GetOrAdd(
            conversationId,
            _ => new List<ChatMessage>());

        lock (history)
        {
            return history.ToList();
        }
    }

    public void AddMessages(
        Guid conversationId,
        IEnumerable<ChatMessage> messages)
    {
        var history = _conversations.GetOrAdd(
            conversationId,
            _ => new List<ChatMessage>());

        lock (history)
        {
            history.AddRange(messages);
        }
    }
}
