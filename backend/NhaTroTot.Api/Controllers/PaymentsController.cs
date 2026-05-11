using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NhaTroTot.Core.DTOs.Payment;
using NhaTroTot.Core.Interfaces;
using System.Security.Claims;
using System.Threading.Tasks;

namespace NhaTroTot.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;

    public PaymentsController(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    [HttpPost("create")]
    [Authorize(Roles = "Tenant")]
    public async Task<IActionResult> CreatePayment([FromBody] CreatePaymentRequestDto request)
    {
        var result = await _paymentService.CreatePaymentInfoAsync(request.InvoiceId, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return Ok(result.Value);
    }

    [HttpPost("webhook")]
    [AllowAnonymous]
    public async Task<IActionResult> SePayWebhook([FromBody] SePayWebhookDto dto)
    {
        await _paymentService.ProcessWebhookAsync(dto);
        return Ok(new { success = true });
    }

    [HttpGet("status/{invoiceId}")]
    [Authorize(Roles = "Tenant")]
    public async Task<IActionResult> GetStatus(int invoiceId)
    {
        var result = await _paymentService.GetPaymentStatusAsync(invoiceId, GetUserId());
        if (!result.IsSuccess) return BadRequest(new { message = result.Error });
        return Ok(new { status = result.Value });
    }

    private int GetUserId() =>
        int.Parse(User.FindFirst(ClaimTypes.NameIdentifier)!.Value);
}
