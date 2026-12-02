using System.Security.Claims;
using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Microsoft.AspNetCore.Authorization;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Authorization;

public sealed class PermissionAuthorizationHandlerTests
{
    [Fact]
    public async Task HandleRequirementAsync_SucceedsForMatchingPermissionClaim()
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(Permissions.ClaimType, Permissions.Requests.Create)
        ],
        authenticationType: "test");
        var requirement = new PermissionRequirement(Permissions.Requests.Create);
        var context = new AuthorizationHandlerContext([requirement], new ClaimsPrincipal(identity), null);
        var handler = new PermissionAuthorizationHandler();

        await handler.HandleAsync(context);

        Assert.True(context.HasSucceeded);
    }

    [Fact]
    public async Task HandleRequirementAsync_FailsWhenPermissionClaimIsMissing()
    {
        var identity = new ClaimsIdentity(
        [
            new Claim(Permissions.ClaimType, Permissions.Requests.Read)
        ],
        authenticationType: "test");
        var requirement = new PermissionRequirement(Permissions.Requests.Create);
        var context = new AuthorizationHandlerContext([requirement], new ClaimsPrincipal(identity), null);
        var handler = new PermissionAuthorizationHandler();

        await handler.HandleAsync(context);

        Assert.False(context.HasSucceeded);
    }
}
