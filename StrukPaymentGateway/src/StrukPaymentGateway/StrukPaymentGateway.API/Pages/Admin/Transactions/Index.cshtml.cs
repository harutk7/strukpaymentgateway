using StrukPaymentGateway.Application.DTOs;
using StrukPaymentGateway.Application.Services;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StrukPaymentGateway.API.Pages.Admin.Transactions;

public class IndexModel : PageModel
{
    private readonly IPaymentService _paymentService;

    public IndexModel(IPaymentService paymentService)
    {
        _paymentService = paymentService;
    }

    public TransactionListDto Transactions { get; set; } = new();
    
    [BindProperty(SupportsGet = true)]
    public string? StatusFilter { get; set; }
    
    [BindProperty(SupportsGet = true)]
    public int CurrentPage { get; set; } = 1;
    
    [BindProperty(SupportsGet = true)]
    public int PageSize { get; set; } = 25;

    public async Task OnGetAsync()
    {
        Transactions = await _paymentService.GetPaymentsAsync(
            status: StatusFilter,
            page: CurrentPage,
            pageSize: PageSize);
    }
}
