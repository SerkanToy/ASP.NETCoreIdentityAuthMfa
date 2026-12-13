namespace NETCoreIdentityMFA.Api.Models.DTOs
{
    public class Veri
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string VeriNo { get; set; }
        public string Explanation { get; set; }
        public ICollection<Tasks> Tasks { get; set; }
    }
}
