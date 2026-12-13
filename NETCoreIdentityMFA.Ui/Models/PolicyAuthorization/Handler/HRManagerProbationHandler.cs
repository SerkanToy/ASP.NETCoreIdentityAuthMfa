using Microsoft.AspNetCore.Authorization;

namespace NETCoreIdentityMFA.Ui.Models.PolicyAuthorization.Handler
{
    public class HRManagerProbationHandler : AuthorizationHandler<HRManagerProbationRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, HRManagerProbationRequirement requirement)
        {
            if(!context.User.HasClaim(c => c.Type == "EmploymentDate"))
            {
                return Task.CompletedTask;
            }

            if(DateTime.TryParse(context.User.FindFirst(c => c.Type == "EmploymentDate")?.Value, out DateTime employmentDate))
            {
                var probation = DateTime.Now - employmentDate;
                if(probation.Days > 30 * requirement.ProbationMonths)
                {
                    context.Succeed(requirement);
                    return Task.CompletedTask;
                }
            }

            return Task.CompletedTask;
        }
    }
}
