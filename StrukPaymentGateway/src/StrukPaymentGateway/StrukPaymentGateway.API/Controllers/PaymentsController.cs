using StrukPaymentGateway.Application.DTOs;
using StrukPaymentGateway.Application.Services;
using Microsoft.AspNetCore.Mvc;

namespace StrukPaymentGateway.API.Controllers;

/// <summary>
/// Payments API controller
/// </summary>
[ApiController]
[Route("api/[controller]")]
[Produces("application/json")]
public class PaymentsController : ControllerBase
{
    private readonly IPaymentService _paymentService;
    private readonly ILogger<PaymentsController> _logger;

    public PaymentsController(
        IPaymentService paymentService,
        ILogger<PaymentsController> logger)
    {
        _paymentService = paymentService;
        _logger = logger;
    }

    /// <summary>
    /// Create a new payment
    /// </summary>
    /// <param name="dto">Payment details</param>
    /// <returns>Payment response with transaction details</returns>
    /// <response code="200">Payment created successfully</response>
    /// <response code="400">Invalid request data</response>
    /// <response code="500">Internal server error</response>
    [HttpPost]
    [ProducesResponseType(typeof(PaymentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status400BadRequest)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status500InternalServerError)]
    public async Task<ActionResult<PaymentResponseDto>> CreatePayment(
        [FromBody] CreatePaymentDto dto)
    {
        if (!ModelState.IsValid)
        {
            return BadRequest(new ErrorResponseDto
            {
                Error = new ErrorDetails
                {
                    Code = "invalid_request",
                    Message = "Validation failed",
                    Details = ModelState
                        .Where(x => x.Value?.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value!.Errors.Select(e => e.ErrorMessage).ToArray()
                        )
                }
            });
        }

        try
        {
            var result = await _paymentService.CreatePaymentAsync(dto);
            
            _logger.LogInformation(
                "Payment created: {TransactionId}, Status: {Status}",
                result.TransactionId,
                result.Status);

            return Ok(result);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Error creating payment for customer {CustomerId}", dto.CustomerId);
            
            return StatusCode(500, new ErrorResponseDto
            {
                Error = new ErrorDetails
                {
                    Code = "processing_error",
                    Message = "An error occurred while processing the payment"
                }
            });
        }
    }

    /// <summary>
    /// Get payment by transaction ID
    /// </summary>
    /// <param name="id">Transaction ID</param>
    /// <returns>Payment details</returns>
    /// <response code="200">Payment found</response>
    /// <response code="404">Payment not found</response>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(PaymentResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(typeof(ErrorResponseDto), StatusCodes.Status404NotFound)]
    public async Task<ActionResult<PaymentResponseDto>> GetPayment(string id)
    {
        var payment = await _paymentService.GetPaymentByIdAsync(id);

        if (payment == null)
        {
            return NotFound(new ErrorResponseDto
            {
                Error = new ErrorDetails
                {
                    Code = "not_found",
                    Message = $"Payment with ID '{id}' not found"
                }
            });
        }

        return Ok(payment);
    }

    /// <summary>
    /// Get list of payments with optional filtering
    /// </summary>
    /// <param name="status">Filter by status (Pending, Processing, Succeeded, Failed)</param>
    /// <param name="customerId">Filter by customer ID</param>
    /// <param name="page">Page number (default: 1)</param>
    /// <param name="pageSize">Items per page (default: 50, max: 100)</param>
    /// <returns>Paginated list of payments</returns>
    /// <response code="200">List of payments</response>
    [HttpGet]
    [ProducesResponseType(typeof(TransactionListDto), StatusCodes.Status200OK)]
    public async Task<ActionResult<TransactionListDto>> GetPayments(
        [FromQuery] string? status = null,
        [FromQuery] string? customerId = null,
        [FromQuery] int page = 1,
        [FromQuery] int pageSize = 50)
    {
        var result = await _paymentService.GetPaymentsAsync(status, customerId, page, pageSize);
        return Ok(result);
    }
}
