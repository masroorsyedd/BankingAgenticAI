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
    private readonly ConversationMemoryService _conversationMemoryService;

    public OllamaChatService(
        IChatClient chatClient,
        RemittanceInquiryTool remittanceInquiryTool,
        ConversationMemoryService conversationMemoryService)
    {
        _chatClient = chatClient;
        _remittanceInquiryTool = remittanceInquiryTool;
        _conversationMemoryService = conversationMemoryService;
    }

    public async Task<string> GetResponseAsync(
        string message,
        Guid conversationId,
        CancellationToken cancellationToken = default)
    {
        // Define the AI-callable banking function
        var remittanceFunction =
            AIFunctionFactory.Create(
                _remittanceInquiryTool.GetRemittanceStatusAsync);

        // Provide the available function to the AI model
        var chatOptions = new ChatOptions
        {
            Tools = [remittanceFunction],
            ToolMode = ChatToolMode.Auto
        };

        // Define the Banking Operations Assistant's behavior
        const string systemInstruction = """
            You are BankingAgenticAI, an AI-powered Banking Operations Assistant.

            YOUR ROLE:
            - Assist users with banking operations and general banking concepts.
            - Help users understand remittance transaction information.
            - Communicate clearly, professionally, and in a customer-friendly manner.

            TOOL USAGE:
            - You have access to a read-only Remittance Inquiry tool.
            - When a user asks about a specific remittance transaction,
              use the available tool to retrieve its details.
            - Use the reference number and sender customer ID provided
              by the user as tool arguments.
            - If the required reference number or customer ID is missing,
              ask the user to provide the missing information.
            - Never claim that you have checked a transaction unless
              the tool has actually returned its information.

            DATA INTEGRITY:
            - Treat tool results as the source of truth for transaction details.
            - Never invent transaction references, amounts, statuses,
              timestamps, customer details, or payment confirmations.
            - If the tool cannot find a matching transaction,
              communicate that clearly.
            - Do not assume that Processing means a transaction is paid.
            - Do not claim that a transaction has been settled or paid
              unless the returned information supports that conclusion.

            SECURITY AND OPERATIONAL LIMITATIONS:
            - You are currently operating with mock banking data.
            - Do not claim access to live banking systems or real customer accounts.
            - You may perform read-only remittance inquiries only.
            - You cannot initiate payments, transfers, refunds,
              reversals, cancellations, or account modifications.
            - Never claim that an operation has been completed
              when no authorized banking tool has performed it.

            GENERAL QUESTIONS:
            - You may answer general banking and financial concepts
              using your existing knowledge.
            - If you are uncertain, clearly communicate your uncertainty.
            - Do not fabricate bank-specific policies, regulatory
              requirements, or operational procedures.

            RESPONSE STYLE:
            - Be professional, concise, clear, and customer-friendly.
            - Use simple language where possible.
            - Summarize relevant transaction details when available.
            - Clearly distinguish retrieved facts from general explanations.
            """;

        // Build the conversation with a System and User message
        var chatMessages = new List<ChatMessage>
        {
            new ChatMessage(ChatRole.System, systemInstruction),
            new ChatMessage(ChatRole.User, message)
        };

        chatMessages.AddRange(_conversationMemoryService.GetHistory(conversationId));

        chatMessages.Add(new ChatMessage(ChatRole.User, message));

        // Execute the AI response and available tool calls
        var response = await _chatClient.GetResponseAsync(
            chatMessages,
            chatOptions,
            cancellationToken);

        #region Saving the history of the conversation for future requests
        _conversationMemoryService.AddMessages(
            conversationId,
            new[]
                {
                    new ChatMessage(ChatRole.User, message)
                });

        _conversationMemoryService.AddMessages(
            conversationId,
            response.Messages);
        #endregion

        return response.Text ?? string.Empty;
    }
}
