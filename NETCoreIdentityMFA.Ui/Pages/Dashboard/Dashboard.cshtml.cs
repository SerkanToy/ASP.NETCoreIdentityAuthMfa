using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NETCoreIdentityMFA.Ui.Pages.Dashboard
{
    [Authorize(AuthenticationSchemes = "CookieAuth", Policy = "AdminOnly")]
    public class DashboardModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
