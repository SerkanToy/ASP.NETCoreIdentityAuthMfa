using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NETCoreIdentityMFA.Ui.Data;

namespace NETCoreIdentityMFA.Api.Controllers
{
    [Authorize]
    //[Authorize(AuthenticationSchemes = "xxxxx")]
    //[Authorize(AuthenticationSchemes = AuthSchemes)]
    [Route("[controller]/[action]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        //private const string AuthSchemes = $"{JwtBearerDefaults.AuthenticationScheme}";
        private readonly Context context;
        //private const string AuthSchemes = $"xxxxx";
        public ProjectController(Context context)
        {
           this.context = context;
        }

        //[Authorize(AuthenticationSchemes = "xxxxx", Policy = "ArchiveDepartman")]

        //[Authorize]
        public async Task<ActionResult> GetAll()
        {
            return Ok(await Task.Run(() => { return context.InputBox.ToList(); }));
        }


    }
}
