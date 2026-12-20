
using System.ComponentModel;
using BankingAgenticAI.Application.Abstractions;
using BankingAgenticAI.Application.DTOs;

namespace BankingAgenticAI.Infrastructure.AI.Tools;

public class RemittanceInquiryTool
{
    private readonly IRemittanceInquiryService _remittanceInquiryService;

    public RemittanceInquiryTool(IRemittanceInquiryService remittanceInquiryService)
    {
        _remittanceInquiryService = remittanceInquiryService;
    }

    [Description(
        "Retrieves the status and details of a remittance transaction " +
        "using its reference number and sender customer ID. " +
        "Use this tool when a customer asks about a remittance.")]
    public async Task<string> GetRemittanceStatusAsync(
        [Description("The remittance transaction reference number.")]
        string referenceNumber,

        [Description("The sender's customer ID.")]
        string customerId,

        CancellationToken cancellationToken = default)
    {
        var request = new RemittanceInquiryRequest
        {
            ReferenceNumber = referenceNumber,
            CustomerId = customerId
        };

        var transaction =
            await _remittanceInquiryService.GetByReferenceAsync(
                request,
                cancellationToken);

        if (transaction is null)
        {
            return "No matching remittance transaction was found. " +
                   "Please verify the reference number and customer ID.";
        }

        return $"""
            Remittance transaction found.

            Reference Number: {transaction.ReferenceNumber}
            Provider: {transaction.Provider}
            Amount: {transaction.Amount} {transaction.Currency}
            Status: {transaction.Status}
            Initiated At: {transaction.InitiatedAt:O}
            Paid At: {transaction.PaidAt?.ToString("O") ?? "Not paid yet"}
            """;
    }
}
