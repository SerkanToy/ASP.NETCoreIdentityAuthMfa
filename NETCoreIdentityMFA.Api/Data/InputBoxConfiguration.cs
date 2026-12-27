using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using NETCoreIdentityMFA.Api.Models.Entities;

namespace NETCoreIdentityMFA.Api.Data
{
    public class InputBoxConfiguration : IEntityTypeConfiguration<InputBox>
    {
        public void Configure(EntityTypeBuilder<InputBox> builder)
        {
            builder.HasKey(u => u.Id);
            builder.HasOne(u => u.UserApp).WithMany(y => y.InputBox).OnDelete(DeleteBehavior.NoAction);
            builder.HasData(inputBox());
        }

        private List<InputBox> inputBox()
        {
            var inputBox = new List<InputBox> {
                new InputBox {
                                Id = "39EE40BF-1D87-427F-89F5-5309609817A7",
                                Name = "InputBox 1",
                                Phone = "0000 000 00 00",
                                FirstName = "InputBox 1",
                                SurName = "InputBox 1",
                                Read = false,
                                NotRead = false,
                                IsDelete = false,
                                Annals = DateOnly.FromDateTime(DateTime.Now),
                                Watch = TimeOnly.FromDateTime(DateTime.Now)
                            },
                new InputBox {
                                Id = "9FD7721A-4E17-4FC9-995F-06AF72F810D5",
                                Name = "InputBox 2",
                                Phone = "0000 000 00 00",
                                FirstName = "InputBox 2",
                                SurName = "InputBox 2",
                                Read = false,
                                NotRead = false,
                                IsDelete = false,
                                Annals = DateOnly.FromDateTime(DateTime.Now),
                                Watch = TimeOnly.FromDateTime(DateTime.Now)
                            },
                new InputBox {
                                Id = "3B5F5B84-1A53-4A6E-BB1F-EDC785747761",
                                Name = "InputBox 3",
                                Phone = "0000 000 00 00",
                                FirstName = "InputBox 3",
                                SurName = "InputBox 3",
                                Read = false,
                                NotRead = false,
                                IsDelete = false,
                                Annals = DateOnly.FromDateTime(DateTime.Now),
                                Watch = TimeOnly.FromDateTime(DateTime.Now)
                            },
                new InputBox {
                                Id = "FB0FADE3-BD29-4D4A-9BEB-8B2ED6B98249",
                                Name = "InputBox 4",
                                Phone = "0000 000 00 00",
                                FirstName = "InputBox 4",
                                SurName = "InputBox 4",
                                Read = false,
                                NotRead = false,
                                IsDelete = false,
                                Annals = DateOnly.FromDateTime(DateTime.Now),
                                Watch = TimeOnly.FromDateTime(DateTime.Now)
                            },
                new InputBox {
                                Id = "167B5D66-B34D-4592-955A-ABAB3DA3D340",
                                Name = "InputBox 5",
                                Phone = "0000 000 00 00",
                                FirstName = "InputBox 5",
                                SurName = "InputBox 5",
                                Read = false,
                                NotRead = false,
                                IsDelete = false,
                                Annals = DateOnly.FromDateTime(DateTime.Now),
                                Watch = TimeOnly.FromDateTime(DateTime.Now)
                            },
                new InputBox {
                                Id = "874A86E9-B0DC-4AC3-8C5E-82821F9AE5F3",
                                Name = "InputBox 6",
                                Phone = "0000 000 00 00",
                                FirstName = "InputBox 6",
                                SurName = "InputBox 6",
                                Read = false,
                                NotRead = false,
                                IsDelete = false,
                                Annals = DateOnly.FromDateTime(DateTime.Now),
                                Watch = TimeOnly.FromDateTime(DateTime.Now)
                            },

            };
            return inputBox;
        }
    }
}
