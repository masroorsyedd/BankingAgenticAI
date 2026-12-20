//Code Flow: User → Qwen → Function Call → RemittanceInquiryTool → Inquiry Service → Qwen → Final Answer (2nd Git Commit)

using BankingAgenticAI.Application.Abstractions;
using BankingAgenticAI.Infrastructure.Services;
using Microsoft.Extensions.AI;
using OllamaSharp;
using BankingAgenticAI.Infrastructure.AI;
using BankingAgenticAI.Infrastructure.AI.Tools;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddScoped<IRemittanceInquiryService, RemittanceInquiryService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register the underlying Ollama client (Using Only this when we are not using function calling)
builder.Services.AddSingleton<OllamaApiClient>(
    _ => new OllamaApiClient(
        new Uri("http://localhost:11434/"),
        "qwen2.5:1.5b"));

// Register the function-calling chat client (Using this when we are using function calling with the above Ollama client)
builder.Services.AddSingleton<IChatClient>(serviceProvider =>
    new FunctionInvokingChatClient(
        serviceProvider.GetRequiredService<OllamaApiClient>(),
        serviceProvider.GetRequiredService<ILoggerFactory>()));

// Register the banking tool
builder.Services.AddScoped<RemittanceInquiryTool>();

// Register our application-level AI service
builder.Services.AddScoped<IAIChatService, OllamaChatService>();

// Register the conversation memory service (Use this to maintain conversation history across multiple requests)
builder.Services.AddSingleton<ConversationMemoryService>();

// Learn more about configuring OpenAPI at https://aka.ms/aspnet/openapi
builder.Services.AddOpenApi();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
