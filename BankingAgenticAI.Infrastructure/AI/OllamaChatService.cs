//USE THIS CODE WHEN USING THE OLLAMA AI MODEL AS A CHATBOT.
//using BankingAgenticAI.Application.Abstractions;
//using Microsoft.Extensions.AI;

//namespace BankingAgenticAI.Infrastructure.AI;

//public class OllamaChatService : IAIChatService
//{
//    private readonly IChatClient _chatClient;

//    public OllamaChatService(IChatClient chatClient)
//    {
//        _chatClient = chatClient;
//    }

//    public async Task<string> GetResponseAsync( string message, CancellationToken cancellationToken = default)
//    {
//        var response = await _chatClient.GetResponseAsync(message, cancellationToken: cancellationToken);
//        return response.Text ?? string.Empty;
//    }
//}

//USE THIS CODE WHEN USING THE OLLAMA AI MODEL WITH FUNCTION CALLING CAPABILITIES AS A CHATBOT.
using BankingAgenticAI.Application.Abstractions;
using BankingAgenticAI.Infrastructure.AI.Tools;
using Microsoft.Extensions.AI; //This library provides the IChatClient interface and related classes for interacting with AI models.

namespace BankingAgenticAI.Infrastructure.AI;

public class OllamaChatService : IAIChatService
{
    private readonly IChatClient _chatClient;
    private readonly RemittanceInquiryTool _remittanceInquiryTool;

    public OllamaChatService(
        IChatClient chatClient,
        RemittanceInquiryTool remittanceInquiryTool)
    {
        _chatClient = chatClient;
        _remittanceInquiryTool = remittanceInquiryTool;
    }

    public async Task<string> GetResponseAsync(
        string message,
        CancellationToken cancellationToken = default)
    {
        // Convert our C# banking method into an AI-callable function
        var remittanceFunction =
            AIFunctionFactory.Create(
                _remittanceInquiryTool.GetRemittanceStatusAsync);

        // Provide the available function to the AI model
        var chatOptions = new ChatOptions
        {
            Tools = [remittanceFunction],
            ToolMode = ChatToolMode.Auto
        };

        // AI can now invoke the banking function when needed
        var response = await _chatClient.GetResponseAsync(
            message,
            chatOptions,
            cancellationToken);

        return response.Text ?? string.Empty;
    }
}
