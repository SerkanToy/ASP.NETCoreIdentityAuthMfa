using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NETCoreIdentityMFA.Ui.Models.DTOs;
using System.Net.Http.Headers;

namespace NETCoreIdentityMFA.Ui.Pages.ProjectList
{
    //[Authorize(AuthenticationSchemes = "CookieAuth", Policy = "HRManager")]
    public class ProjectListModel : PageModel
    {
        [BindProperty]
        public List<Veri> Projects { get; set; }
        private readonly IHttpClientFactory httpClientFactory;
        private readonly IConfiguration configuration;
        public ProjectListModel(IHttpClientFactory httpClientFactory, IConfiguration configuration)
        {
            this.httpClientFactory = httpClientFactory;
            this.configuration = configuration;
        }
        public async Task OnGet()
        {
            /*var httpClient = httpClientFactory.CreateClient("Api");
            var res = await httpClient.PostAsJsonAsync("Auth/login", new LoginDto { Email = "admin@admin.com", Password = "password" });
            res.EnsureSuccessStatusCode();
            DenemDto strJwt = await res.Content.ReadFromJsonAsync<DenemDto>() ?? new DenemDto();
            //res.RequestMessage.Headers.Authorization = new AuthenticationHeaderValue("Bearer", strJwt!.AccessToken);             
            httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", strJwt!.AccessToken);
            //httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("SerkanToy", strJwt!.AccessToken);
            Projects = await httpClient.GetFromJsonAsync<List<Veri>>("Project/GetAll") ?? new List<Veri>();*/
        }
    }
}
