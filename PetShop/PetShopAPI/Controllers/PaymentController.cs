using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Configuration;
using System.Net.Mime;

namespace PetShopAPI.Controllers;

[ApiController]
[Route("api/[controller]")]
public class PaymentController : ControllerBase
{
    private readonly IConfiguration _configuration;
    private readonly ILogger<PaymentController> _logger;

    public PaymentController(IConfiguration configuration, ILogger<PaymentController> logger)
    {
        _configuration = configuration;
        _logger = logger;
    }

    /// <summary>
    /// (TẠM THỜI) Tạo payment link giả lập cho PayOS để FE test luồng.
    /// Sau này có thể thay bằng gọi SDK PayOS hoặc REST API chính thức.
    /// </summary>
    [HttpPost("create-payment-link")]
    [Consumes(MediaTypeNames.Application.Json)]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult CreatePaymentLink([FromBody] CreateLinkDto request)
    {
        try
        {
            if (request.Amount <= 0) return BadRequest(new { message = "Amount must be greater than 0" });
            if (string.IsNullOrWhiteSpace(request.ProductName)) return BadRequest(new { message = "Product name is required" });

            var frontendUrl = _configuration["ClientUrls:Frontend"] ?? "http://localhost:5173";

            // Fake checkout URL (demo) – FE vẫn có thể redirect để test luồng
            var fakeCheckoutUrl = $"{frontendUrl}/payment-demo?amount={request.Amount}&productName={Uri.EscapeDataString(request.ProductName)}";

            _logger.LogInformation("Returning demo checkout URL for amount {Amount}", request.Amount);

            return Ok(new { checkoutUrl = fakeCheckoutUrl });
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating (demo) payment link");
            return StatusCode(500, new { message = "Error: " + ex.Message });
        }
    }

    /// <summary>
    /// (TẠM THỜI) Webhook stub cho PayOS – chỉ log lại dữ liệu.
    /// </summary>
    [HttpPost("webhook")]
    public ActionResult HandleWebhook([FromBody] object payload)
    {
        _logger.LogInformation("Received PayOS webhook payload: {Payload}", payload);
        return Ok(new { message = "Webhook received (demo)" });
    }
}

public class CreateLinkDto
{
    public int Amount { get; set; }
    public string ProductName { get; set; } = string.Empty;
}