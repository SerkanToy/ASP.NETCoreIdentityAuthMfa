using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using NETCoreIdentityMFA.Ui.Models.DTOs;

namespace NETCoreIdentityMFA.Ui.Pages.ProjectList
{
    [Authorize(AuthenticationSchemes = "CookieAuth", Policy = "HRManager")]
    public class ProjectListModel : PageModel
    {
        [BindProperty]
        public List<Veri> Projects { get; set; }
        private readonly IHttpClientFactory httpClientFactory;
        public ProjectListModel(IHttpClientFactory httpClientFactory)
        {
            this.httpClientFactory = httpClientFactory;
        }
        public async Task OnGet()
        {
            var client = httpClientFactory.CreateClient("Api");
            Projects = await client.GetFromJsonAsync<List<Veri>>("Project/GetAll") ?? new List<Veri>();
        }
    }
}
