using Microsoft.AspNetCore.Identity;
using System.ComponentModel.DataAnnotations.Schema;

namespace NETCoreIdentityMFA.Api.Models.Entities.Users
{
    public class RoleApp : IdentityRole<string>
    {
        public RoleApp()
        {
            Id = Guid.CreateVersion7().ToString(); //Id = Guid.CreateVersion7();
            CreateAt = DateTime.UtcNow;
            IsActive = true;
            Roles = new List<UserRoleBridge>();
        }

        public DateTime CreateAt { get; set; }
        public bool IsActive { get; set; }
        [NotMapped]
        public ICollection<UserRoleBridge> Roles { get; set; }
    }
}