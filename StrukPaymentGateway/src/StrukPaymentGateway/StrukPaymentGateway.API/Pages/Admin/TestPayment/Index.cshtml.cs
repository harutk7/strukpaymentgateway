using Microsoft.AspNetCore.Mvc.RazorPages;

namespace StrukPaymentGateway.API.Pages.Admin.TestPayment;

public class IndexModel : PageModel
{
    public void OnGet()
    {
        // Page loads - no server-side logic needed
        // All payment processing happens via JavaScript/API
    }
}
