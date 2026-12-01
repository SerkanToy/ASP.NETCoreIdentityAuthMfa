using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NETCoreIdentityMFA.Api.Models.Entities.Users;
using System.Security.Cryptography;

namespace NETCoreIdentityMFA.Api.Data.UserCon
{
    public class UserConfiguration : IEntityTypeConfiguration<UserApp>
    {
        public void Configure(EntityTypeBuilder<UserApp> builder)
        {
            builder.HasKey(u => u.Id);
            builder.HasIndex(u => u.Email).IsUnique();
           // builder.HasMany(u => u.Roles).WithOne(y => y.UserApp).OnDelete(DeleteBehavior.NoAction);
            builder.HasData(User());
        }

        private UserApp User()
        {
            var user = new UserApp
            {
                Id = "150dc89a-d3d0-40d0-9899-d71c0d04f7c7",
                Email = "xxx@xxx.com",
                PhoneNumber = "0(000) 000 00 00",
                LastName = "Xxxxxxx",
                FirstName = "Xxx",
                UserName = "XXX",
                NormalizedUserName = "XXX",
                NormalizedEmail = "XXX@XXX.COM",
                SecurityStamp = Guid.NewGuid().ToString(),
                ConcurrencyStamp = Guid.NewGuid().ToString(),
                EmailConfirmed = true
            };
            user.CreateUserId = user.Id;
            user.PasswordHash = CreatePasswordHash(user, "Xxx123.");
            return user;
        }

        private string CreatePasswordHash(UserApp user, string password)
        {
            var passwordHash = new PasswordHasher<UserApp>();
            return passwordHash.HashPassword(user, password);
        }


    }
}
