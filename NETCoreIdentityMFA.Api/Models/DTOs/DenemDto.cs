using System.Security.Claims;

namespace NETCoreIdentityMFA.Api.Models.DTOs
{
    public class DenemDto
    {
        public string AccessToken { get; set; }
        public DateTime ExpiresAt { get; set; }
    }
}
