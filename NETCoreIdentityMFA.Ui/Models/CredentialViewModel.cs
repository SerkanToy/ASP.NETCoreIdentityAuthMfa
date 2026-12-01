using System.ComponentModel.DataAnnotations;

namespace NETCoreIdentityMFA.Ui.Models
{
    public class CredentialViewModel
    {
        public CredentialViewModel()
        {
            IsPersistent = true;
        }
        [Required(ErrorMessage = "*")]
        public string UserName { get; set; } = string.Empty;

        [Required(ErrorMessage = "*")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;
        public bool IsPersistent { get; set; }
    }
}
