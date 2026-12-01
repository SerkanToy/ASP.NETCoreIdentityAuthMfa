using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NETCoreIdentityMFA.Api.Models.Entities.Users;

namespace NETCoreIdentityMFA.Api.Data.UserCon
{
    public class RoleConfiguration : IEntityTypeConfiguration<RoleApp>
    {
        public void Configure(EntityTypeBuilder<RoleApp> builder)
        {
            builder.ToTable("Roles");
            builder.HasKey(u => u.Id);
            //builder.HasMany(u => u.Roles).WithOne(y => y.RoleApp).OnDelete(DeleteBehavior.NoAction);
            builder.HasData(roles());
        }

        private List<RoleApp> roles()
        {
            var role = new List<RoleApp>
            {
                new RoleApp { Id = "72C6B9EA-6F50-4A59-9E82-4FF583443E38", Name = "Admin", NormalizedName = "ADMIN", ConcurrencyStamp = "57AA576B-CDFC-419B-8931-B87610968C26" },
                new RoleApp { Id = "CF8D876A-3533-4308-AD9C-8108AB47F9D0", Name = "Normal", NormalizedName = "NORMAL", ConcurrencyStamp = "DAD5A942-2152-4B60-ACD8-0D5E60A32963" },
                new RoleApp { Id = "3DB60F47-CACF-435A-BB1E-CCD8C7F86873", Name = "Technical", NormalizedName = "TECHNICAL", ConcurrencyStamp = "722F9B03-43AA-4B0A-AD14-5D1777DE506C" },
                new RoleApp { Id = "65101C14-C363-4715-9A58-C0F8A60188D1", Name = "Manager", NormalizedName = "MANAGER", ConcurrencyStamp = "21E52A10-B6FE-4748-913F-25872E628423" },
                new RoleApp { Id = "9F4B3900-6644-4A45-8D7C-BC2E3B0EBBDF", Name = "Archive", NormalizedName = "ARCHIVE", ConcurrencyStamp = "7DC15A1B-4A16-4A30-A22E-6F54FD874E46" }
            };
            return role;
        }
    }
}
