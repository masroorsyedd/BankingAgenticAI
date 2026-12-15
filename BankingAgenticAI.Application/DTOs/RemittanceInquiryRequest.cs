
namespace BankingAgenticAI.Application.DTOs;

public class RemittanceInquiryRequest
{
    public string ReferenceNumber { get; set; } = string.Empty;

    public string CustomerId { get; set; } = string.Empty;
}
