using System.Text.Json.Serialization;

namespace NETCoreIdentityMFA.Ui.Models
{
    public class JwtToken
    {
        [JsonPropertyName("access_token")]
        public string AccessToken { get; set; }
        [JsonPropertyName("expires_at")]
        public DateTime ExpiresAt { get; set; }
    }
}
