namespace NETCoreIdentityMFA.Api.Models.Entities
{
    public class Contact
    {
        public Contact()
        {
            Id = Guid.CreateVersion7().ToString();
        }

        public string Id { get; set; }
        public string Name { get; set; }
        public int SurName { get; set; }
        public int Declaration { get; set; }
    }
}
