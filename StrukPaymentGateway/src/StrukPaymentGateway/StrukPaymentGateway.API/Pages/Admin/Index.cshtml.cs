using StrukPaymentGateway.Application.DTOs;
using StrukPaymentGateway.Application.Services;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StrukPaymentGateway.API.Pages.Admin;

public class IndexModel : PageModel
{
    private readonly IPaymentService _paymentService;

    public IndexModel(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public int TotalTransactions { get; set; }
    public int SucceededCount { get; set; }
    public int FailedCount { get; set; }
    public decimal TotalVolume { get; set; }
    public List<PaymentResponseDto> RecentTransactions { get; set; } = new();

    public async Task OnGetAsync()
    {
        // Get all transactions
        var allTransactions = await _paymentService.GetPaymentsAsync(page: 1, pageSize: 100);

        TotalTransactions = allTransactions.Total;
        SucceededCount = allTransactions.Data.Count(t => t.Status == "Succeeded");
        FailedCount = allTransactions.Data.Count(t => t.Status == "Failed");
        TotalVolume = allTransactions.Data
            .Where(t => t.Status == "Succeeded")
            .Sum(t => t.Amount);

        // Get recent 10 transactions
        var recent = await _paymentService.GetPaymentsAsync(page: 1, pageSize: 10);
        RecentTransactions = recent.Data;
    }
}
