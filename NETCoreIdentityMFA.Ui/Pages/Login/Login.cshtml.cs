using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NETCoreIdentityMFA.Ui.Models;
using NETCoreIdentityMFA.Ui.Models.DTOs;
using System.Net.Http.Headers;
using System.Security.Claims;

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
            try
            {
                if (!ModelState.IsValid) return Page();
                var value = await GetT(path: "Auth/login", email: Credential.UserName, password: Credential.Password);
                if (value is null)
                {
                    ModelState.AddModelError("404", "Kullanıcı Bulunamadı");
                    return Page();
                }
                var token = value.AccessToken;
                var decode = new System.IdentityModel.Tokens.Jwt.JwtSecurityTokenHandler().ReadJwtToken(token).Claims;
                var claims = new List<Claim>();

                if (decode.Any())
                {
                    foreach (var item in decode)
                    {
                        claims.Add(new Claim(item.Type, item.Value));
                    }
                }

                var identity = new ClaimsIdentity(claims, "CookieAuth");
                ClaimsPrincipal claimsPrincipal = new ClaimsPrincipal(identity);

                var authProperties = new AuthenticationProperties
                {
                    IsPersistent = Credential.IsPersistent
                };

                await HttpContext.SignInAsync("CookieAuth", claimsPrincipal);
                return await Task.Run(() => { return RedirectToPage("/Index"); });
            }
            catch (Exception ex)
            {
                throw;
            }           

            /*var httpClient = httpClientFactory.CreateClient("Api");
            var res = await httpClient.PostAsJsonAsync("Auth/login", new LoginDto { Email = Credential.UserName, Password = Credential.Password });
            res.EnsureSuccessStatusCode();
            DenemDto strJwt = await res.Content.ReadFromJsonAsync<DenemDto>() ?? new DenemDto();
            //res.RequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", strJwt!.AccessToken);             
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", strJwt!.AccessToken);
            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("SerkanToy", strJwt!.AccessToken);
            //Projects = await httpClient.GetFromJsonAsync<List<Veri>>("Project/GetAll") ?? new List<Veri>();*/            
        }

        private async Task<JwtToken?> GetT(string path, string email, string password)
        {
            var httpClient = httpClientFactory.CreateClient("Api");
            JwtToken strJwt = null;
            var res = await httpClient.PostAsJsonAsync(path, new LoginDto { Email = email, Password = password });
            if(!res.IsSuccessStatusCode)
                return await Task.Run(() => { return strJwt; });

            res.EnsureSuccessStatusCode();
            strJwt = await res.Content.ReadFromJsonAsync<JwtToken>() ?? new JwtToken();
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", strJwt!.AccessToken);

            return await Task.Run(() => { return strJwt; });
        }
    }
}
