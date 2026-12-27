using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using Microsoft.IdentityModel.Tokens;
using NETCoreIdentityMFA.Api.Models.DTOs;
using NETCoreIdentityMFA.Api.Models.Entities.Users;
using NETCoreIdentityMFA.Ui.Data;
using System.Net;
using System.Security.Claims;

namespace NETCoreIdentityMFA.Api.Controllers
{
    [Route("[controller]/[action]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IConfiguration configuration;
        private readonly Context context;
        private readonly UserManager<UserApp> userManager;

        public AuthController(IConfiguration configuration, Context context, UserManager<UserApp> userManager)
        {
            this.configuration = configuration;
            this.context = context;
            this.userManager = userManager;
        }

        [HttpPost,ActionName("login")]
        public async Task<ActionResult<DenemDto>> Authenticate([FromBody] LoginDto loginDto)
        {
            if(!ModelState.IsValid)
                return BadRequest(ModelState);

            var user = await userManager.FindByEmailAsync(loginDto.Email);

            if (user is null)
            {
                ModelState.AddModelError("404", "Kullanıcı Bulunamadı");
                return BadRequest(new
                {
                    Title = "404",
                    Status = StatusCodes.Status404NotFound,
                });
            }
                

            var isUser = await userManager.CheckPasswordAsync(user,loginDto.Password);

            if (isUser)
            {
                var claims = new List<Claim> 
                { 
                    new Claim(ClaimTypes.Name, loginDto.Email),
                    new Claim(ClaimTypes.Email, loginDto.Email),
                    new Claim(ClaimTypes.NameIdentifier, loginDto.Password),
                    //new Claim(ClaimTypes., "Admin,Manager,Archive"),
                    new Claim("FullName","Admin ADMİN"),
                    new Claim("Departman","Archive"),  
                    new Claim("Admin","true"),
                    new Claim("EmploymentDate","2026-01-01")
                };

                var expiresAt = DateTime.UtcNow.AddMinutes(10);
                return Ok(new DenemDto
                {
                    AccessToken = CreateToken(claims, expiresAt),
                    ExpiresAt = expiresAt
                });

            }

            ModelState.AddModelError("Unauthorized", "You are not authorized to access the endpoint.");
            return Unauthorized(new
            {
                Title = "Unauthorized",
                Status = StatusCodes.Status401Unauthorized,
            });
        }

        private string CreateToken(List<Claim> claims, DateTime expiresAt)
        {
            var claimsDic = new Dictionary<string, object>();
            if(claims != null && claims.Count > 0)
            {
                 foreach (var item in claims)
                 {
                    claimsDic.Add(item.Type, item.Value);
                 }
            }
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(claims),
                Expires = expiresAt,                
                SigningCredentials = new SigningCredentials(
                    new SymmetricSecurityKey(
                            System.Text.Encoding.UTF8.GetBytes(
                                configuration["Jwt:Key"] ??string.Empty)), 
                            SecurityAlgorithms.HmacSha256Signature),
                Issuer = configuration["Jwt:Issuer"],
                Audience = configuration["Jwt:Audience"],
                Claims = claimsDic,
                NotBefore = DateTime.UtcNow
            };

            var tokenHandler = new JsonWebTokenHandler();

            return tokenHandler.CreateToken(tokenDescriptor);
        }
    }
}
