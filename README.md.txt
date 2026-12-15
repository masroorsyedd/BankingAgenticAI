# BankingAgenticAI

An AI-powered Banking Operations Assistant built with **ASP.NET Core, .NET 10, Clean Architecture, Ollama, and Microsoft.Extensions.AI**.

The goal of this project is to develop an intelligent banking assistant that can understand banking-related queries, retrieve information through authorized banking services, and provide evidence-based responses.

The initial focus is Home Remittance operations, particularly remittance inquiry and investigation scenarios involving providers such as Ria, EZRemit, and MoneyGram.

> **Project status:** Initial AI chat integration and remittance inquiry API completed. Agentic capabilities and AI Function Calling are planned for upcoming development.

---

## 1. Project Objectives

The long-term objective is to build a Banking Operations Agent capable of:

- Understanding customer banking queries.
- Investigating home remittance transactions.
- Retrieving transaction information through authorized banking APIs.
- Understanding remittance and settlement statuses.
- Providing responses based on actual banking data.
- Using AI tools/function calling to interact with application services.
- Applying banking-specific validation, security, and authorization rules.

### Example Use Case

A customer asks:

"My Ria remittance has been processing for five hours. Can you investigate why the beneficiary has not received the funds?"

The intended agent workflow:

1. Understand the customer's request.
2. Identify the relevant remittance inquiry operation.
3. Invoke the authorized remittance inquiry tool.
4. Retrieve the transaction information.
5. Interpret the actual result.
6. Provide an evidence-based response.

The above workflow is a future target. The current implementation does not yet provide AI-driven tool calling.

---

## 2. Technology Stack

| Technology | Version / Details |
|---|---|
| .NET | 10.0 |
| ASP.NET Core Web API | .NET 10 |
| C# | .NET 10 compatible |
| Architecture | Clean Architecture |
| Local LLM Runtime | Ollama |
| AI Model | Qwen 2.5 1.5B |
| Ollama Integration | OllamaSharp 5.5.2 |
| AI Abstraction | Microsoft.Extensions.AI 11.1.0 |
| API Documentation | Swagger / Swashbuckle |
| IDE | Visual Studio 2026 / VS Code |
| Operating Systems | Windows 11 / Ubuntu Linux |

---

## 3. Solution Architecture

The solution follows Clean Architecture principles.

```text
BankingAgenticAI
│
├── BankingAgenticAI.Api
│   ├── Controllers
│   │   ├── AIChatController.cs
│   │   └── RemittanceController.cs
│   └── Program.cs
│
├── BankingAgenticAI.Application
│   ├── Abstractions
│   │   ├── IAIChatService.cs
│   │   └── IRemittanceInquiryService.cs
│   └── DTOs
│       ├── ChatRequest.cs
│       └── RemittanceInquiryRequest.cs
│
├── BankingAgenticAI.Domain
│   ├── Entities
│   │   └── RemittanceTransaction.cs
│   └── Enums
│       └── RemittanceStatus.cs
│
└── BankingAgenticAI.Infrastructure
    ├── AI
    │   └── OllamaChatService.cs
    └── Services
        └── RemittanceInquiryService.cs
```

### Project Responsibilities

**BankingAgenticAI.Api**
- Exposes REST API endpoints.
- Handles HTTP requests and responses.
- Configures dependency injection.
- Provides Swagger documentation.

**BankingAgenticAI.Application**
- Contains service abstractions and DTOs.
- Defines application-level contracts.
- Keeps business operations independent of infrastructure implementations.

**BankingAgenticAI.Domain**
- Contains core banking domain entities.
- Defines remittance statuses and domain concepts.

**BankingAgenticAI.Infrastructure**
- Implements application service contracts.
- Integrates the application with Ollama.
- Currently provides mock remittance transaction data.

### Project References

```text
Application     → Domain

Infrastructure  → Application
Infrastructure  → Domain

API             → Application
API             → Infrastructure
```

---

## 4. Completed Development

### 4.1 Clean Architecture Setup

Created the following projects:

- BankingAgenticAI.Api
- BankingAgenticAI.Application
- BankingAgenticAI.Domain
- BankingAgenticAI.Infrastructure

Configured project references according to Clean Architecture principles.

### 4.2 Ollama Local LLM Setup

Installed Ollama and configured the local model:

```text
Model: qwen2.5:1.5b
Runtime: Ollama
Default endpoint: http://localhost:11434
```

Verified that Ollama was running and tested the model through its interactive interface.

### 4.3 NuGet Packages

Installed the following packages in the Infrastructure project:

```text
OllamaSharp                  5.5.2
Microsoft.Extensions.AI     11.1.0
```

Configured OllamaSharp as the provider implementation for the `IChatClient` abstraction.

### 4.4 Remittance Domain

Created the `RemittanceTransaction` entity with:

- Transaction ID
- Reference number
- Provider
- Amount
- Currency
- Sender customer ID
- Beneficiary name
- Remittance status
- Initiation timestamp
- Payment timestamp

Implemented the `RemittanceStatus` enumeration:

```csharp
public enum RemittanceStatus
{
    Initiated = 1,
    Processing = 2,
    Paid = 3,
    Rejected = 4,
    Cancelled = 5,
    OnHold = 6,
    SettlementPending = 7
}
```

### 4.5 Remittance Inquiry API

Created:

```text
POST /api/Remittance/inquiry
```

Implemented:
- Request validation.
- Reference number matching.
- Customer ID matching.
- Transaction retrieval.
- Not Found and Bad Request responses.

**Current implementation:** In-memory mock transaction data. No production banking system or database is connected yet.

Sample request:

```json
{
  "referenceNumber": "RIA-10001",
  "customerId": "CUST-001"
}
```

### 4.6 AI Chat Integration

Created the `IAIChatService` abstraction and implemented `OllamaChatService`.

Configured dependency injection for:

- `IChatClient`
- `OllamaApiClient`
- `IAIChatService`

The application now communicates with the locally hosted Qwen model through Ollama.

### 4.7 First AI Chat API

Created:

```text
POST /api/AIChat/chat
```

Sample request:

```json
{
  "message": "Hello! Introduce yourself in two sentences."
}
```

Sample response:

```json
{
  "success": true,
  "response": "Hello! I'm doing great, thank you! How can I assist you today?"
}
```

Successfully tested the API through Swagger.

---

## 5. Prerequisites

To continue development on another machine, install:

1. Git
2. .NET 10 SDK
3. Ollama
4. Visual Studio Code or another compatible C# IDE
5. Qwen 2.5 1.5B model

The machine must have sufficient RAM and storage for the local model and development environment.

---

## 6. Running the Project on Ubuntu / Linux

### Step 1: Clone the repository

```bash
git clone <YOUR_GITHUB_REPOSITORY_URL>
cd BankingAgenticAI
```

### Step 2: Verify .NET installation

```bash
dotnet --version
```

The project targets .NET 10.

### Step 3: Install and verify Ollama

Install Ollama using the official installation instructions:

https://ollama.com/download

Verify installation:

```bash
ollama --version
```

### Step 4: Download the AI model

```bash
ollama pull qwen2.5:1.5b
```

### Step 5: Verify Ollama

```bash
curl http://localhost:11434
```

Expected response:

```text
Ollama is running
```

If Ollama is not running, start its service using the appropriate method for your Linux installation.

### Step 6: Restore NuGet packages

```bash
dotnet restore
```

### Step 7: Build the solution

```bash
dotnet build
```

### Step 8: Run the API

```bash
dotnet run --project BankingAgenticAI.Api
```

Use the HTTPS or HTTP URL printed in the terminal to access Swagger.

For example:

```text
https://localhost:<port>/swagger
```

Note: The HTTPS development certificate may need to be configured on a new Linux machine.

---

## 7. API Endpoints

| HTTP Method | Endpoint | Purpose |
|---|---|---|
| POST | `/api/AIChat/chat` | Send a message to the local AI model |
| POST | `/api/Remittance/inquiry` | Retrieve a remittance transaction |

Swagger is used to explore and test the available endpoints.

---

## 8. Current Limitations

The following capabilities have not yet been implemented:

- AI Function Calling / Tool Calling.
- AI-driven remittance inquiry.
- Agent planning and execution loop.
- Database persistence.
- Integration with actual banking systems.
- Customer authentication and authorization.
- Settlement inquiry.
- Investigation case creation.
- Retrieval-Augmented Generation (RAG).
- Audit logging and production-grade observability.

The current remittance data is mock data and must not be treated as real banking information.

---

## 9. Development Roadmap

### Phase 1 — Foundation (Completed)

- [x] Create Clean Architecture solution.
- [x] Create banking domain entities.
- [x] Implement remittance inquiry service.
- [x] Create remittance inquiry API.
- [x] Install Ollama.
- [x] Download Qwen 2.5 1.5B.
- [x] Integrate OllamaSharp.
- [x] Integrate Microsoft.Extensions.AI.
- [x] Create AI chat service.
- [x] Create AI chat API.
- [x] Test first AI response through Swagger.

### Phase 2 — AI Function Calling

- [ ] Understand AI Function Calling.
- [ ] Integrate function calling using Microsoft.Extensions.AI.
- [ ] Convert remittance inquiry functionality into an AI tool.
- [ ] Allow the AI model to select and invoke the remittance inquiry tool.
- [ ] Return actual tool results to the model.
- [ ] Generate responses grounded in retrieved banking data.
- [ ] Implement tool execution guardrails.

### Phase 3 — Banking Agent Development

- [ ] Build an agent orchestration workflow.
- [ ] Implement account inquiry.
- [ ] Implement transaction inquiry.
- [ ] Implement settlement inquiry.
- [ ] Implement investigation case creation with authorization.
- [ ] Introduce planning and execution loops.

### Phase 4 — Data and Integration

- [ ] Integrate SQL Server or PostgreSQL.
- [ ] Implement Entity Framework Core.
- [ ] Replace mock data with persistent storage.
- [ ] Integrate authorized banking APIs.
- [ ] Add Redis caching where appropriate.

### Phase 5 — Advanced Agentic AI

- [ ] Implement RAG for banking SOPs and policies.
- [ ] Explore multi-agent architecture.
- [ ] Integrate messaging through RabbitMQ or Kafka.
- [ ] Implement observability and distributed tracing.
- [ ] Add comprehensive security and audit logging.

---

## 10. Security Principles

This project is intended for banking-related experimentation and learning.

The following principles will guide further development:

- Never commit production credentials, API keys, or customer information.
- Authenticate and authorize customers before accessing their banking information.
- Do not trust customer identifiers supplied directly by an unverified request.
- Keep banking operations read-only initially.
- Do not allow an AI model to independently execute financial transactions, reversals, refunds, or account modifications.
- Require appropriate authorization and human approval for sensitive operations.
- Validate and audit all tool executions.

---

## 11. Development Philosophy

The project is being developed incrementally, with emphasis on understanding the underlying concepts rather than simply implementing code.

The development approach includes:

- Clean Architecture and separation of concerns.
- Reusable application abstractions.
- Provider-independent AI integration through Microsoft.Extensions.AI.
- Locally hosted LLM experimentation through Ollama.
- Banking-specific use cases.
- Security, validation, and controlled tool execution.

---

## 12. Project Status

**Current milestone:** First successful AI Chat API integrated with Ollama and Qwen 2.5 1.5B.

**Next milestone:** AI Function Calling using Microsoft.Extensions.AI and integration with the existing Remittance Inquiry Service.

---

*Built as a continuous learning and engineering project exploring Agentic AI in Banking Operations.*