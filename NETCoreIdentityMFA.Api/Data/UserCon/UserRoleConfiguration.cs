using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NETCoreIdentityMFA.Api.Models.Entities.Users;

namespace NETCoreIdentityMFA.Api.Data.UserCon
{
    public class UserRoleConfiguration : IEntityTypeConfiguration<UserRoleBridge>
    {
        public void Configure(EntityTypeBuilder<UserRoleBridge> builder)
        {
            builder.ToTable("UserRoles");
            builder.HasKey(ur => new { ur.UserId, ur.RoleId });
            builder.HasData(roles());
           /*builder.HasOne(ur => ur.UserApp)
                    .WithMany(u => u.Roles)
                    .HasForeignKey(ur => ur.UserId)
                    .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(ur => ur.RoleApp)
                    .WithMany(r => r.Roles)
                    .HasForeignKey(ur => ur.RoleId)
                    .OnDelete(DeleteBehavior.NoAction);*/
        }

        private List<UserRoleBridge> roles()
        {
            var role = new List<UserRoleBridge>
            {
                new UserRoleBridge { UserId = "150dc89a-d3d0-40d0-9899-d71c0d04f7c7", RoleId = "72C6B9EA-6F50-4A59-9E82-4FF583443E38" },
                new UserRoleBridge { UserId = "150dc89a-d3d0-40d0-9899-d71c0d04f7c7", RoleId = "CF8D876A-3533-4308-AD9C-8108AB47F9D0" },
                new UserRoleBridge { UserId = "150dc89a-d3d0-40d0-9899-d71c0d04f7c7", RoleId = "3DB60F47-CACF-435A-BB1E-CCD8C7F86873" },
                new UserRoleBridge { UserId = "150dc89a-d3d0-40d0-9899-d71c0d04f7c7", RoleId = "65101C14-C363-4715-9A58-C0F8A60188D1" },
                new UserRoleBridge { UserId = "150dc89a-d3d0-40d0-9899-d71c0d04f7c7", RoleId = "9F4B3900-6644-4A45-8D7C-BC2E3B0EBBDF" }
            };
            return role;
        }
    }
}
