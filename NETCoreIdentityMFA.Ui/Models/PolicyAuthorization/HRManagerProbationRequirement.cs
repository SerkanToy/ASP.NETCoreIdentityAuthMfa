using Microsoft.AspNetCore.Authorization;

namespace NETCoreIdentityMFA.Ui.Models.PolicyAuthorization
{
    public class HRManagerProbationRequirement: IAuthorizationRequirement
    {
        public HRManagerProbationRequirement(int probationMonths)
        {
            ProbationMonths = probationMonths;
        }

        public int ProbationMonths { get; }
    }


    
}
