using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace NETCoreIdentityMFA.Api.Controllers
{
    [Route("[controller]")]
    [ApiController]
    public class ContactController : ControllerBase
    {
        public async Task<ActionResult> GetAll()
        {
            return Ok();
        }
    }
}
