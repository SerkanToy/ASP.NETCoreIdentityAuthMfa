using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NETCoreIdentityMFA.Api.Models.Entities.Users;

namespace NETCoreIdentityMFA.Api.Data.UserCon
{
    public class AppUserTokenConfiguration : IEntityTypeConfiguration<AppUserToken>
    {
        public void Configure(EntityTypeBuilder<AppUserToken> builder)
        {
           //builder.HasOne(u => u.UserApp).WithMany(y => y.Tokens).OnDelete(DeleteBehavior.NoAction);
        }    
    }
}
