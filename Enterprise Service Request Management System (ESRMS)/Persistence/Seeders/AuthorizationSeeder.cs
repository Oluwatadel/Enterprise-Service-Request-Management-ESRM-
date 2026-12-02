using System.Security.Claims;
using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Constants;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence.Seeders;

public sealed class AuthorizationSeeder(
    AppDbContext dbContext,
    RoleManager<ApplicationRole> roleManager,
    UserManager<ApplicationUser> userManager,
    IConfiguration configuration,
    ILogger<AuthorizationSeeder> logger)
{
    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await SeedRolesAndPermissionsAsync(cancellationToken);
        await SeedAdministratorAsync(cancellationToken);
    }

    private async Task SeedRolesAndPermissionsAsync(CancellationToken cancellationToken)
    {
        foreach (var roleSeed in AuthorizationSeedData.RolePermissions)
        {
            cancellationToken.ThrowIfCancellationRequested();

            var role = await roleManager.FindByNameAsync(roleSeed.Key);
            if (role is null)
            {
                role = new ApplicationRole(roleSeed.Key);
                var createRoleResult = await roleManager.CreateAsync(role);
                EnsureSucceeded(createRoleResult, $"Creating role '{roleSeed.Key}'");
            }

            var existingClaims = await roleManager.GetClaimsAsync(role);
            foreach (var permission in roleSeed.Value)
            {
                cancellationToken.ThrowIfCancellationRequested();

                var permissionExists = existingClaims.Any(claim =>
                    claim.Type == Permissions.ClaimType &&
                    claim.Value == permission);

                if (permissionExists)
                {
                    continue;
                }

                var addClaimResult = await roleManager.AddClaimAsync(
                    role,
                    new Claim(Permissions.ClaimType, permission));
                EnsureSucceeded(addClaimResult, $"Adding permission '{permission}' to role '{roleSeed.Key}'");
                existingClaims.Add(new Claim(Permissions.ClaimType, permission));
            }
        }
    }

    private async Task SeedAdministratorAsync(CancellationToken cancellationToken)
    {
        var email = configuration["AuthorizationSeed:Administrator:Email"];
        var password = configuration["AuthorizationSeed:Administrator:Password"];

        if (string.IsNullOrWhiteSpace(email) && string.IsNullOrWhiteSpace(password))
        {
            logger.LogInformation(
                "No bootstrap administrator credentials were configured; role and permission seeding completed without creating a user.");
            return;
        }

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
        {
            throw new InvalidOperationException(
                "Configure both AuthorizationSeed:Administrator:Email and AuthorizationSeed:Administrator:Password to seed the administrator user.");
        }

        var firstName = configuration["AuthorizationSeed:Administrator:FirstName"];
        var lastName = configuration["AuthorizationSeed:Administrator:LastName"];
        if (string.IsNullOrWhiteSpace(firstName) || string.IsNullOrWhiteSpace(lastName))
        {
            throw new InvalidOperationException(
                "Configure AuthorizationSeed:Administrator:FirstName and AuthorizationSeed:Administrator:LastName to seed the administrator user.");
        }

        cancellationToken.ThrowIfCancellationRequested();

        var departmentName = configuration["AuthorizationSeed:Administrator:Department"];
        if (string.IsNullOrWhiteSpace(departmentName))
        {
            departmentName = "Administration";
        }

        var department = await dbContext.Departments
            .SingleOrDefaultAsync(item => item.Name == departmentName, cancellationToken);

        if (department is null)
        {
            department = new Department(departmentName, "Initial department for the system administrator.");
            await dbContext.Departments.AddAsync(department, cancellationToken);
            await dbContext.SaveChangesAsync(cancellationToken);
        }

        var administrator = await userManager.FindByEmailAsync(email);
        if (administrator is null)
        {
            administrator = new ApplicationUser(firstName, lastName, department.Id, email)
            {
                UserName = email
            };

            var createUserResult = await userManager.CreateAsync(administrator, password);
            EnsureSucceeded(createUserResult, "Creating the bootstrap administrator user");
        }

        if (!await userManager.IsInRoleAsync(administrator, RoleNames.Administrator))
        {
            var addToRoleResult = await userManager.AddToRoleAsync(administrator, RoleNames.Administrator);
            EnsureSucceeded(addToRoleResult, "Assigning the Administrator role to the bootstrap user");
        }

        logger.LogInformation("The configured bootstrap administrator is ready.");
    }

    private static void EnsureSucceeded(IdentityResult result, string operation)
    {
        if (result.Succeeded)
        {
            return;
        }

        var errors = string.Join("; ", result.Errors.Select(error => error.Description));
        throw new DomainException($"{operation} failed: {errors}");
    }
}
