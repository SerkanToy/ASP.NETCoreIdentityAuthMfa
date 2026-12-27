namespace NETCoreIdentityMFA.Ui.Models.DTOs
{
    public class Veri
    {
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
    }
}
