
using BankingAgenticAI.Application.Abstractions;
using BankingAgenticAI.Application.DTOs;
using Microsoft.AspNetCore.Mvc;

namespace BankingAgenticAI.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class RemittanceController : ControllerBase
{
    private readonly IRemittanceInquiryService _remittanceInquiryService;

    public RemittanceController(
        IRemittanceInquiryService remittanceInquiryService)
    {
        _remittanceInquiryService = remittanceInquiryService;
    }

    [HttpPost("inquiry")]
    public async Task<IActionResult> GetRemittance(
        [FromBody] RemittanceInquiryRequest request,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.ReferenceNumber) ||
            string.IsNullOrWhiteSpace(request.CustomerId))
        {
            return BadRequest("Reference number and customer ID are required.");
        }

        var transaction = await _remittanceInquiryService.GetByReferenceAsync(
            request,
            cancellationToken);

        if (transaction is null)
        {
            return NotFound("No matching remittance transaction was found.");
        }

        return Ok(transaction);
    }
}
