
using BankingAgenticAI.Application.Abstractions;
using BankingAgenticAI.Application.DTOs;
using BankingAgenticAI.Domain.Entities;
using BankingAgenticAI.Domain.Enums;

namespace BankingAgenticAI.Infrastructure.Services;

public class RemittanceInquiryService : IRemittanceInquiryService
{
    // Temporary in-memory data for our first implementation.
    // Later, we will replace this with SQL Server / Banking API.

    private readonly List<RemittanceTransaction> _transactions =
    [
        new RemittanceTransaction
        {
            Id = Guid.NewGuid(),
            ReferenceNumber = "RIA-10001",
            Provider = "Ria",
            Amount = 50000,
            Currency = "PKR",
            SenderCustomerId = "CUST-001",
            BeneficiaryName = "Ahmed Khan",
            Status = RemittanceStatus.Processing,
            InitiatedAt = DateTime.UtcNow.AddHours(-5)
        },
        new RemittanceTransaction
        {
            Id = Guid.NewGuid(),
            ReferenceNumber = "RIA-10002",
            Provider = "Ria",
            Amount = 75000,
            Currency = "PKR",
            SenderCustomerId = "CUST-002",
            BeneficiaryName = "Ali Ahmed",
            Status = RemittanceStatus.Paid,
            InitiatedAt = DateTime.UtcNow.AddHours(-8),
            PaidAt = DateTime.UtcNow.AddHours(-6)
        }
    ];

    public Task<RemittanceTransaction?> GetByReferenceAsync(
        RemittanceInquiryRequest request,
        CancellationToken cancellationToken = default)
    {
        var transaction = _transactions.FirstOrDefault(x =>
            x.ReferenceNumber.Equals(
                request.ReferenceNumber,
                StringComparison.OrdinalIgnoreCase)
            && x.SenderCustomerId == request.CustomerId);

        return Task.FromResult(transaction);
    }
}
