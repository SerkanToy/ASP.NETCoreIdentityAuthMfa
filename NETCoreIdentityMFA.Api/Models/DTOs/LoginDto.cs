using System.ComponentModel.DataAnnotations;

namespace NETCoreIdentityMFA.Api.Models.DTOs
{
    public class LoginDto
    {
        [EmailAddress(ErrorMessage = "Invalid email address")]
        public string Email { get; set; } = string.Empty;
        [DataType(DataType.Password)]
        [MinLength(4, ErrorMessage = "Password must be at least 6 characters long")]
        public string Password { get; set; } = string.Empty;
    }





}
