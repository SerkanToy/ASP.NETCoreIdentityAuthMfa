using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.RazorPages;

namespace NETCoreIdentityMFA.Ui.Pages.Management
{
    [Authorize(AuthenticationSchemes = "CookieAuth", Policy = "ManagerOnly")]
    public class ManagementModel : PageModel
    {
        public void OnGet()
        {
        }
    }
}
