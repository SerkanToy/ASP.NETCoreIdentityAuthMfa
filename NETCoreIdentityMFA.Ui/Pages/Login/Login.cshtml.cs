using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NETCoreIdentityMFA.Ui.Models;
using NETCoreIdentityMFA.Ui.Models.DTOs;
using System.Net.Http.Headers;

namespace NETCoreIdentityMFA.Ui.Pages.Login
{
    public class LoginModel : PageModel
    {
        [BindProperty]
        public CredentialViewModel Credential { get; set; } = new CredentialViewModel();
        private readonly IHttpClientFactory httpClientFactory;

        public LoginModel(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }

        public void OnGet()
        {
        }

        public async Task<IActionResult> OnPostLoginDataAsync(string? ReturnUrl = null)
        {
            if (!ModelState.IsValid) return Page();

            var httpClient = httpClientFactory.CreateClient("Api");
            var res = await httpClient.PostAsJsonAsync("Auth/login", new LoginDto { Email = Credential.UserName, Password = Credential.Password });
            res.EnsureSuccessStatusCode();
            DenemDto strJwt = await res.Content.ReadFromJsonAsync<DenemDto>() ?? new DenemDto();
            //res.RequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", strJwt!.AccessToken);             
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", strJwt!.AccessToken);
            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("SerkanToy", strJwt!.AccessToken);
            //Projects = await httpClient.GetFromJsonAsync<List<Veri>>("Project/GetAll") ?? new List<Veri>();

            /*if (Credential.UserName == "admin@admin.com" && Credential.Password == "password")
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

            }*/

            return Page();
        }
    }
}
