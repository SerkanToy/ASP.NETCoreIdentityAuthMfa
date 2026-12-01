using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace NETCoreIdentityMFA.Ui.Models.PolicyAuthorization.Handler
{
    public class DepartmanAuthorizationHandler : AuthorizationHandler<DepartmanAuthorizationRequirement>
    {
        protected override Task HandleRequirementAsync(AuthorizationHandlerContext context, DepartmanAuthorizationRequirement requirement)
        {
            if(context.User == null)
            {
                return Task.CompletedTask;
            }

            if(context.User.IsInRole("Admin"))
            {
                context.Succeed(requirement);
                return Task.CompletedTask;
            }

            var currentUserId = context.User.FindFirstValue(ClaimTypes.NameIdentifier);

            if (currentUserId == null)
            {
                return Task.CompletedTask;
            }

            if(DepartmanOperations.Archive == requirement.DepartmanName)
            {
                context.Succeed(requirement);
            }

            if (DepartmanOperations.PrintingHouse == requirement.DepartmanName)
            {
                context.Fail();
            }

            return Task.CompletedTask;
        }
    }
}
