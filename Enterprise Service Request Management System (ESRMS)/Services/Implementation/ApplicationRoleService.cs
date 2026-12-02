using System.Security.Claims;
using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Dto;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Interfaces;
using Microsoft.AspNetCore.Identity;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;

public sealed class ApplicationRoleService(
    RoleManager<ApplicationRole> roleManager,
    IApplicationRoleRepository repository) : IApplicationRoleService
{
    public async Task<ApplicationRole> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return await roleManager.FindByIdAsync(id.ToString())
            ?? throw new NotFoundException($"Role '{id}' was not found.");
    }

    public async Task<ApplicationRole> GetByNameAsync(string name, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        return await roleManager.FindByNameAsync(name)
            ?? throw new NotFoundException($"Role '{name}' was not found.");
    }

    public async Task<PagedResult<ApplicationRoleDto>> GetPagedAsync(
        PagedQuery query,
        CancellationToken cancellationToken = default)
    {
        var page = await repository.GetPagedAsync(query, cancellationToken);
        var items = page.Items.Select(role => new ApplicationRoleDto(
            role.Id,
            role.Name,
            role.Description,
            role.CreatedAt,
            role.UpdatedAt)).ToList();

        return new PagedResult<ApplicationRoleDto>(items, page.PageNumber, page.PageSize, page.TotalCount);
    }

    public async Task<ApplicationRole> CreateAsync(
        ApplicationRole entity,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var result = await roleManager.CreateAsync(entity);
        EnsureSucceeded(result);
        return entity;
    }

    public async Task<ApplicationRole> UpdateAsync(
        Guid id,
        ApplicationRole entity,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        if (id != entity.Id)
        {
            throw new DomainException("Role ID mismatch.");
        }

        var existingRole = await GetByIdAsync(id, cancellationToken);
        existingRole.Name = entity.Name;
        existingRole.Description = entity.Description;
        existingRole.UpdatedAt = DateTime.UtcNow;

        var result = await roleManager.UpdateAsync(existingRole);
        EnsureSucceeded(result);
        return existingRole;
    }

    public async Task DeleteAsync(Guid id, CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();

        var role = await GetByIdAsync(id, cancellationToken);
        var result = await roleManager.DeleteAsync(role);
        EnsureSucceeded(result);
    }

    public async Task<IReadOnlyList<string>> GetPermissionsAsync(
        string roleName,
        CancellationToken cancellationToken = default)
    {
        var role = await GetByNameAsync(roleName, cancellationToken);
        var claims = await roleManager.GetClaimsAsync(role);

        return claims
            .Where(claim => claim.Type == Permissions.ClaimType)
            .Select(claim => claim.Value)
            .Distinct(StringComparer.Ordinal)
            .ToArray();
    }

    public async Task AddPermissionAsync(
        string roleName,
        string permission,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);

        var role = await GetByNameAsync(roleName, cancellationToken);
        var claims = await roleManager.GetClaimsAsync(role);
        if (claims.Any(claim => claim.Type == Permissions.ClaimType && claim.Value == permission))
        {
            return;
        }

        var result = await roleManager.AddClaimAsync(
            role,
            new Claim(Permissions.ClaimType, permission));
        EnsureSucceeded(result);
    }

    public async Task RemovePermissionAsync(
        string roleName,
        string permission,
        CancellationToken cancellationToken = default)
    {
        cancellationToken.ThrowIfCancellationRequested();
        ArgumentException.ThrowIfNullOrWhiteSpace(permission);

        var role = await GetByNameAsync(roleName, cancellationToken);
        var claims = await roleManager.GetClaimsAsync(role);
        var matchingClaims = claims
            .Where(claim => claim.Type == Permissions.ClaimType && claim.Value == permission)
            .ToArray();

        foreach (var claim in matchingClaims)
        {
            var result = await roleManager.RemoveClaimAsync(role, claim);
            EnsureSucceeded(result);
        }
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
