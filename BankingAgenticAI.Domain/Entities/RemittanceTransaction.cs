
using BankingAgenticAI.Domain.Enums;

namespace BankingAgenticAI.Domain.Entities;

public class RemittanceTransaction
{
    public Guid Id { get; set; }

    public string ReferenceNumber { get; set; } = string.Empty;

    public string Provider { get; set; } = string.Empty;

    public decimal Amount { get; set; }

    public string Currency { get; set; } = "PKR";

    public string SenderCustomerId { get; set; } = string.Empty;

    public string BeneficiaryName { get; set; } = string.Empty;

    public RemittanceStatus Status { get; set; }

    public DateTime InitiatedAt { get; set; }

    public DateTime? PaidAt { get; set; }
}
