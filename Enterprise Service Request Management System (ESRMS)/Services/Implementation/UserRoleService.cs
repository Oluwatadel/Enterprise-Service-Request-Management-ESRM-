using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;

public sealed class UserRoleService(
    UserManager<ApplicationUser> userManager,
    RoleManager<ApplicationRole> roleManager) : IUserRoleService
{
    public async Task<IReadOnlyList<string>> GetRolesForUserAsync(
        Guid userId,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await GetUserAsync(userId);
        var roles = await userManager.GetRolesAsync(user);
        return roles.ToArray();
    }

    public async Task AddUserToRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await GetUserAsync(userId);

        if (await roleManager.FindByNameAsync(roleName) is null)
        {
            throw new NotFoundException($"Role '{roleName}' was not found.");
        }

        var result = await userManager.AddToRoleAsync(user, roleName);
        EnsureSucceeded(result);
    }

    public async Task RemoveUserFromRoleAsync(
        Guid userId,
        string roleName,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        var user = await GetUserAsync(userId);

        if (await roleManager.FindByNameAsync(roleName) is null)
        {
            throw new NotFoundException($"Role '{roleName}' was not found.");
        }

        var result = await userManager.RemoveFromRoleAsync(user, roleName);
        EnsureSucceeded(result);
    }

    private async Task<ApplicationUser> GetUserAsync(Guid userId)
    {
        return await userManager.FindByIdAsync(userId.ToString())
            ?? throw new NotFoundException($"User '{userId}' was not found.");
    }

    private static void EnsureSucceeded(IdentityResult result)
    {
        if (!result.Succeeded)
        {
            var errors = string.Join("; ", result.Errors.Select(error => error.Description));
            throw new DomainException(errors);
        }
    }
}
