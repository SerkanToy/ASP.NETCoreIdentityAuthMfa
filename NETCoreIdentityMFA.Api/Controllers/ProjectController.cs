using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using NETCoreIdentityMFA.Api.Models.DTOs;

namespace NETCoreIdentityMFA.Api.Controllers
{
    //[Authorize]
    //[Authorize(AuthenticationSchemes = "SerkanToy")]
    [Authorize(AuthenticationSchemes = AuthSchemes)]
    [Route("[controller]/[action]")]
    [ApiController]
    public class ProjectController : ControllerBase
    {
        //private const string AuthSchemes = $"{JwtBearerDefaults.AuthenticationScheme}";
        private const string AuthSchemes = $"SerkanToy";
        public ProjectController()
        {
           
        }

        //[Authorize(AuthenticationSchemes = "SerkanToy", Policy = "ArchiveDepartman")]
       
        //[Authorize]
        public async Task<ActionResult> GetAll()
        {
            return Ok(await Task.Run(() => { return GetAllProjects(); }));
        }


        [Authorize]
        public async Task<ActionResult> GetAllTwo()
        {
            return Ok(await Task.Run(() => { return GetAllProjects(); }));
        }

        private List<Veri> GetAllProjects()
        {
            return new List<Veri>
            {
                new Veri {
                    Id = 1,
                    VeriNo = $"{Guid.CreateVersion7()}",
                    Name = "Project 1",
                    Explanation = "This is a sample project.",
                    Tasks = new List<Tasks>
                    {
                        new Tasks { Id = 1, Name = "Task 1", Description = "This is a sample task." },
                        new Tasks { Id = 2, Name = "Task 2", Description = "This is another sample task." },
                        new Tasks { Id = 3, Name = "Task 3", Description = "This is yet another sample task." }
                    }
                },
                 new Veri{
                    Id = 2,
                    VeriNo = $"{Guid.CreateVersion7()}",
                    Name = "Project 2",
                    Explanation = "This is another sample project.",
                    Tasks = new List<Tasks>
                    {
                        new Tasks { Id = 4, Name = "Task 4", Description = "This is a sample task." },
                        new Tasks { Id = 5, Name = "Task 5", Description = "This is another sample task." },
                        new Tasks { Id = 6, Name = "Task 6", Description = "This is yet another sample task." }
                    }
                },
                 new Veri {
                    Id = 3,
                    VeriNo = $"{Guid.CreateVersion7()}",
                    Name = "Project 3",
                    Explanation = "This is yet another sample project.",
                    Tasks = new List<Tasks>
                    {
                        new Tasks   { Id = 7, Name = "Task 7", Description = "This is a sample task." },
                        new Tasks { Id = 8, Name = "Task 8", Description = "This is another sample task." },
                        new Tasks { Id = 9, Name = "Task 9", Description = "This is yet another sample task." }
                    }
                },
            };
        }
    }
}
