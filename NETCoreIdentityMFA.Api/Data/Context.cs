using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Diagnostics;
using NETCoreIdentityMFA.Api.Models.Entities;
using NETCoreIdentityMFA.Api.Models.Entities.Users;

namespace NETCoreIdentityMFA.Ui.Data
{
    public class Context : IdentityDbContext<UserApp, RoleApp, string, UserClaim, UserRoleBridge, UserLogin, IdentityRoleClaim<string>, AppUserToken>
    {
        public Context(DbContextOptions<Context> dbContext) : base(dbContext)
        {

        }

        public DbSet<UserApp> Users { get; set; }
        public DbSet<RoleApp> Roles { get; set; }
        public DbSet<UserRoleBridge> UserRoles { get; set; }
        public DbSet<AppUserToken> UserTokens { get; set; }
        public DbSet<UserClaim> UserClaim { get; set; }
        public DbSet<UserLogin> UserLogin { get; set; }
        public DbSet<RoleClaim> RoleClaim { get; set; }
        public DbSet<InputBox> InputBox { get; set; }
        public DbSet<Contact> Contact { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.ConfigureWarnings(warnings => warnings.Ignore(RelationalEventId.PendingModelChangesWarning));
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(typeof(Context).Assembly);
            base.OnModelCreating(modelBuilder);
        }
    }
}
