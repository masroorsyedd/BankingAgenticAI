
using BankingAgenticAI.Application.DTOs;
using BankingAgenticAI.Domain.Entities;

namespace BankingAgenticAI.Application.Abstractions;

public interface IRemittanceInquiryService
{
    Task<RemittanceTransaction?> GetByReferenceAsync(
        RemittanceInquiryRequest request,
        CancellationToken cancellationToken = default);
}
