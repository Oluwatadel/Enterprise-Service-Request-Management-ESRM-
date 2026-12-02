using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Authorization;

public sealed class PermissionPolicyProviderTests
{
    [Fact]
    public async Task GetPolicyAsync_CreatesPolicyForPermissionName()
    {
        var provider = new PermissionPolicyProvider(Options.Create(new AuthorizationOptions()));

        var policy = await provider.GetPolicyAsync("Permission:requests.read");

        Assert.NotNull(policy);
        Assert.Contains(
            policy.Requirements,
            requirement => requirement is PermissionRequirement permission &&
                           permission.Permission == Permissions.Requests.Read);
    }

    [Fact]
    public void AddPermissionAuthorization_RegistersPermissionHandlerAlongsideFrameworkHandlers()
    {
        var services = new ServiceCollection();
        services.AddPermissionAuthorization();

        using var serviceProvider = services.BuildServiceProvider();
        using var scope = serviceProvider.CreateScope();

        var handlers = scope.ServiceProvider.GetServices<IAuthorizationHandler>();

        Assert.Contains(handlers, handler => handler is PermissionAuthorizationHandler);
        Assert.IsType<PermissionPolicyProvider>(
            serviceProvider.GetRequiredService<IAuthorizationPolicyProvider>());
    }
}
