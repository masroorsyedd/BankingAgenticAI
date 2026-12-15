using BankingAgenticAI.Application.Abstractions;
using BankingAgenticAI.Infrastructure.Services;
using Microsoft.Extensions.AI;
using OllamaSharp;
using BankingAgenticAI.Infrastructure.AI;
using Microsoft.Extensions.DependencyInjection;

var builder = WebApplication.CreateBuilder(args);
// Add services to the container.
builder.Services.AddScoped<IRemittanceInquiryService, RemittanceInquiryService>();

builder.Services.AddControllers();

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register local Ollama AI model
builder.Services.AddSingleton<IChatClient>(
    _ => new OllamaApiClient(
        new Uri("http://localhost:11434/"),
        "qwen2.5:1.5b"));

// Register our application-level AI service
builder.Services.AddScoped<IAIChatService, OllamaChatService>();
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
