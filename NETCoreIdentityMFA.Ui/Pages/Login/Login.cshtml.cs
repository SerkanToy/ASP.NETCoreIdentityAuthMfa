using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NETCoreIdentityMFA.Ui.Models;
using System.Security.Claims;

namespace NETCoreIdentityMFA.Ui.Pages.Login
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public CredentialViewModel Credential { get; set; } = new CredentialViewModel();
        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostLoginDataAsync(string? ReturnUrl = null)
        {
            if (!ModelState.IsValid) return Page();

            if (Credential.UserName == "admin@admin.com" && Credential.Password == "password")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, Credential.UserName),
                    new Claim(ClaimTypes.NameIdentifier, Credential.Password),
                    new Claim(ClaimTypes.Email, Credential.UserName),
                    new Claim(ClaimTypes.Role, "Admin,Manager,Archive"),
                    new Claim("FullName","Admin ADMİN"),
                    //new Claim("Departman","Archive"),  
                    new Claim("Admin","true"),
                    new Claim("EmploymentDate","2026-01-01")
                };

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = Credential.IsPersistent
                };

                await HttpContext.SignInAsync("CookieAuth", claimsPrincipal);
                return await Task.Run(() => { return RedirectToPage("/Index"); });  

            }

            if (Credential.UserName == "archive@admin.com" && Credential.Password == "password")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, Credential.UserName),
                    new Claim(ClaimTypes.NameIdentifier, Credential.Password),
                    new Claim(ClaimTypes.Email, Credential.UserName),
                    new Claim(ClaimTypes.Role, "Archive"),
                    new Claim("FullName","Archive ARCHIVE"),
                    new Claim("Departman","Archive")
                };

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = Credential.IsPersistent
                };

                await HttpContext.SignInAsync("CookieAuth", claimsPrincipal);
                return await Task.Run(() => { return RedirectToPage("/Index"); });

            }

            if (Credential.UserName == "manager@admin.com" && Credential.Password == "password")
            {
                var claims = new List<Claim>
                {
                    new Claim(ClaimTypes.Name, Credential.UserName),
                    new Claim(ClaimTypes.NameIdentifier, Credential.Password),
                    new Claim(ClaimTypes.Email, Credential.UserName),
                    new Claim(ClaimTypes.Role, "Manager"),
                    new Claim("FullName","Manager MANAGER"),
                    new Claim("Manager","true")
                };

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = Credential.IsPersistent
                };

                await HttpContext.SignInAsync("CookieAuth", claimsPrincipal);
                return await Task.Run(() => { return RedirectToPage("/Index"); });

            }
            
            return Page();
        }
    }
}
