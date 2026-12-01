using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NETCoreIdentityMFA.Ui.Models;
using NETCoreIdentityMFA.Ui.Models.PolicyAuthorization;

namespace NETCoreIdentityMFA.Ui.Pages.Employees
{
    public class EmployeesModel : PageModel
    {
        private readonly IAuthorizationService _authorizationService;
        public EmployeesModel(IAuthorizationService authorizationService)
        {
            _authorizationService = authorizationService;
        }
        public async Task<IActionResult> OnGet()
        {
            var authResult = await _authorizationService.AuthorizeAsync(
                        User, new { }, new DepartmanAuthorizationRequirement(DepartmanOperations.Archive));

            if (authResult.Succeeded)
            {
                return Forbid(); // Returns 403 Forbidden if user doesn't own the article
                //return await Task.Run(() => { return RedirectToPage("/Index"); });
            }

            return Page();
        }
    }
}
