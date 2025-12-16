using StrukPaymentGateway.Application.DTOs;
using StrukPaymentGateway.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StrukPaymentGateway.API.Pages.Admin.Transactions;

public class DetailsModel : PageModel
{
    private readonly IPaymentService _paymentService;

    public DetailsModel(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public PaymentResponseDto? Transaction { get; set; }

    public async Task<IActionResult> OnGetAsync(string? id)
    {
        if (string.IsNullOrEmpty(id))
        {
            return NotFound();
        }

        Transaction = await _paymentService.GetPaymentByIdAsync(id);

        if (Transaction == null)
        {
            return NotFound();
        }

        return Page();
    }
}
