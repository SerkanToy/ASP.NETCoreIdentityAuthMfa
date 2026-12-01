using Microsoft.AspNetCore.Authorization;

namespace NETCoreIdentityMFA.Ui.Models.PolicyAuthorization
{
    public class DepartmanAuthorizationRequirement: IAuthorizationRequirement
    {
        public string DepartmanName { get; }
        public DepartmanAuthorizationRequirement(string DepartmanName)
        {
            this.DepartmanName = DepartmanName;
        }
    }
}

 