using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NETCoreIdentityMFA.Ui.Models;
using NETCoreIdentityMFA.Ui.Models.DTOs;
using NETCoreIdentityMFA.Ui.Models.PolicyAuthorization;
using System.Diagnostics;
using System.Net.Http.Headers;

namespace NETCoreIdentityMFA.Ui.Pages.Employees
{
    public class EmployeesModel : PageModel
    {
        [BindProperty]
        public List<Veri> Projects { get; set; }
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;
        private readonly IAuthorizationService _authorizationService;
        public EmployeesModel(IAuthorizationService authorizationService, IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            _authorizationService = authorizationService;
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
        }
        public async Task<IActionResult> OnGet()
        {
            /*var authResult = await _authorizationService.AuthorizeAsync(
                        User, new { }, new DepartmanAuthorizationRequirement(DepartmanOperations.Archive));

            if (authResult.Succeeded)
            {
                return Forbid(); // Returns 403 Forbidden if user doesn't own the article
                //return await Task.Run(() => { return RedirectToPage("/Index"); });
            }*/

            var httpClient = httpClientFactory.CreateClient("Api");
            var res = await httpClient.PostAsJsonAsync("Auth/login", new LoginDto { Email = "admin@admin.com", Password = "password" });
            res.EnsureSuccessStatusCode();
            DenemDto strJwt = await res.Content.ReadFromJsonAsync<DenemDto>() ?? new DenemDto();
            //res.RequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", strJwt!.AccessToken);             
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", strJwt!.AccessToken);
            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("SerkanToy", strJwt!.AccessToken);
            Projects = await httpClient.GetFromJsonAsync<List<Veri>>("Project/GetAll") ?? new List<Veri>();

            return Page();
        }
    }
}
