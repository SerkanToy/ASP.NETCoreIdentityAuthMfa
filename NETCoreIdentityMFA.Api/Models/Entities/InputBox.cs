using Microsoft.EntityFrameworkCore;
using NETCoreIdentityMFA.Api.Models.Entities.Users;

namespace NETCoreIdentityMFA.Api.Models.Entities
{
    public class InputBox
    {
        public InputBox()
        {
            Id = Guid.CreateVersion7().ToString();
        }

        public string Id { get; set; }
        public string Name { get; set; }
        public string Phone { get; set; }
        public string FirstName { get; set; }
        public string SurName { get; set; }
        public bool Read { get; set; }
        public bool NotRead { get; set; }
        public bool IsDelete { get; set; }
        public DateOnly Annals { get; set; }
        public TimeOnly Watch { get; set; }
        public UserApp? UserApp { get; set; }
        public string? UserId { get; set; }
    }
}
