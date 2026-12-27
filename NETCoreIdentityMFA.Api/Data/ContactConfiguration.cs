using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NETCoreIdentityMFA.Api.Models.Entities;

namespace NETCoreIdentityMFA.Api.Data
{
    public class ContactConfiguration : IEntityTypeConfiguration<Contact>
    {
        public void Configure(EntityTypeBuilder<Contact> builder)
        {
            builder.HasKey(u => u.Id);
        }
    }
}
