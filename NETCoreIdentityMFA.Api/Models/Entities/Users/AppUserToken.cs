using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace NETCoreIdentityMFA.Api.Models.Entities.Users
{
    public class AppUserToken : IdentityUserToken<string>
    {
        public DateTime Expires { get; set; }
        [NotMapped]
        public UserApp UserApp { get; set; }
    }
}
