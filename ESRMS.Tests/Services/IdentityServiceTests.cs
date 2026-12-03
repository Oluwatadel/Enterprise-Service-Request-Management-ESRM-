using System.Security.Claims;
using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Exceptions;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Entities;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Paging;
using Enterprise_Service_Request_Management_System__ESRMS_.Repository.Interfaces;
using Enterprise_Service_Request_Management_System__ESRMS_.Services.Implementation;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Moq;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Services;

public sealed class IdentityServiceTests
{
    [Fact]
    public async Task ApplicationRoleService_CreatesRoleAndMapsRolePage()
    {
        var role = new ApplicationRole("SupportOfficer", "Handles service requests.");
        var roleManager = CreateRoleManager();
        roleManager.Setup(item => item.CreateAsync(role)).ReturnsAsync(IdentityResult.Success);
        var repository = new Mock<IApplicationRoleRepository>();
        repository.Setup(item => item.GetPagedAsync(It.IsAny<PagedQuery>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync(new PagedResult<ApplicationRole>([role], 1, 10, 1));
        var service = new ApplicationRoleService(roleManager.Object, repository.Object);

        var created = await service.CreateAsync(role);
        var page = await service.GetPagedAsync(new PagedQuery { PageSize = 10 });

        Assert.Same(role, created);
        var dto = Assert.Single(page.Items);
        Assert.Equal("SupportOfficer", dto.Name);
        Assert.Equal("Handles service requests.", dto.Description);
        roleManager.Verify(item => item.CreateAsync(role), Times.Once);
    }

    [Fact]
    public async Task ApplicationRoleService_UpdatesAndDeletesExistingRole()
    {
        var id = Guid.NewGuid();
        var existing = new ApplicationRole("Employee") { Id = id };
        var proposed = new ApplicationRole("Staff", "General staff") { Id = id };
        var roleManager = CreateRoleManager();
        roleManager.Setup(item => item.FindByIdAsync(id.ToString())).ReturnsAsync(existing);
        roleManager.Setup(item => item.UpdateAsync(existing)).ReturnsAsync(IdentityResult.Success);
        roleManager.Setup(item => item.DeleteAsync(existing)).ReturnsAsync(IdentityResult.Success);
        var repository = new Mock<IApplicationRoleRepository>();
        var service = new ApplicationRoleService(roleManager.Object, repository.Object);

        var updated = await service.UpdateAsync(id, proposed);
        await service.DeleteAsync(id);

        Assert.Same(existing, updated);
        Assert.Equal("Staff", existing.Name);
        Assert.Equal("General staff", existing.Description);
        Assert.NotEqual(default, existing.UpdatedAt);
        roleManager.Verify(item => item.DeleteAsync(existing), Times.Once);
    }

    [Fact]
    public async Task ApplicationRoleService_DistinguishesMissingRolesAndMismatchedIds()
    {
        var roleManager = CreateRoleManager();
        var repository = new Mock<IApplicationRoleRepository>();
        var service = new ApplicationRoleService(roleManager.Object, repository.Object);
        var role = new ApplicationRole("Employee");

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByIdAsync(Guid.NewGuid()));
        await Assert.ThrowsAsync<NotFoundException>(() => service.GetByNameAsync("Missing"));
        await Assert.ThrowsAsync<DomainException>(() => service.UpdateAsync(Guid.NewGuid(), role));
    }

    [Fact]
    public async Task ApplicationRoleService_UsesOnlyDistinctPermissionClaims()
    {
        var role = new ApplicationRole("Employee");
        var roleManager = CreateRoleManager();
        roleManager.Setup(item => item.FindByNameAsync("Employee")).ReturnsAsync(role);
        roleManager.Setup(item => item.GetClaimsAsync(role)).ReturnsAsync(new List<Claim>
        {
            new(Permissions.ClaimType, Permissions.Requests.Read),
            new(Permissions.ClaimType, Permissions.Requests.Read),
            new(ClaimTypes.Name, "Employee")
        });
        var service = new ApplicationRoleService(roleManager.Object, new Mock<IApplicationRoleRepository>().Object);

        var permissions = await service.GetPermissionsAsync("Employee");

        Assert.Equal([Permissions.Requests.Read], permissions);
    }

    [Fact]
    public async Task ApplicationRoleService_AddsPermissionOnceAndRemovesMatchingClaims()
    {
        var role = new ApplicationRole("Employee");
        var permissionClaim = new Claim(Permissions.ClaimType, Permissions.Requests.Read);
        var roleManager = CreateRoleManager();
        roleManager.Setup(item => item.FindByNameAsync("Employee")).ReturnsAsync(role);
        roleManager.SetupSequence(item => item.GetClaimsAsync(role))
            .ReturnsAsync(new List<Claim>())
            .ReturnsAsync(new List<Claim> { permissionClaim });
        roleManager.Setup(item => item.AddClaimAsync(role, It.Is<Claim>(claim => claim.Value == "requests.create")))
            .ReturnsAsync(IdentityResult.Success);
        roleManager.Setup(item => item.RemoveClaimAsync(role, permissionClaim)).ReturnsAsync(IdentityResult.Success);
        var service = new ApplicationRoleService(roleManager.Object, new Mock<IApplicationRoleRepository>().Object);

        await service.AddPermissionAsync("Employee", "requests.create");
        await service.RemovePermissionAsync("Employee", Permissions.Requests.Read);

        roleManager.Verify(item => item.AddClaimAsync(role, It.IsAny<Claim>()), Times.Once);
        roleManager.Verify(item => item.RemoveClaimAsync(role, permissionClaim), Times.Once);
    }

    [Fact]
    public async Task ApplicationRoleService_DoesNotAddDuplicatePermissionClaim()
    {
        var role = new ApplicationRole("Employee");
        var roleManager = CreateRoleManager();
        roleManager.Setup(item => item.FindByNameAsync("Employee")).ReturnsAsync(role);
        roleManager.Setup(item => item.GetClaimsAsync(role)).ReturnsAsync(new List<Claim>
        {
            new(Permissions.ClaimType, Permissions.Requests.Read)
        });
        var service = new ApplicationRoleService(roleManager.Object, new Mock<IApplicationRoleRepository>().Object);

        await service.AddPermissionAsync("Employee", Permissions.Requests.Read);

        roleManager.Verify(item => item.AddClaimAsync(role, It.IsAny<Claim>()), Times.Never);
    }

    [Fact]
    public async Task ApplicationRoleService_RejectsBlankPermissionAndIdentityFailures()
    {
        var role = new ApplicationRole("Employee");
        var roleManager = CreateRoleManager();
        roleManager.Setup(item => item.CreateAsync(role)).ReturnsAsync(IdentityResult.Failed(
            new IdentityError { Description = "Role name is already used." }));
        var service = new ApplicationRoleService(roleManager.Object, new Mock<IApplicationRoleRepository>().Object);

        await Assert.ThrowsAsync<ArgumentException>(() => service.AddPermissionAsync("Employee", " "));
        var exception = await Assert.ThrowsAsync<DomainException>(() => service.CreateAsync(role));
        Assert.Contains("already used", exception.Message);
    }

    [Fact]
    public async Task UserRoleService_ReadsAndChangesUserRoles()
    {
        var user = CreateUser();
        var role = new ApplicationRole("Employee");
        var userManager = CreateUserManager();
        var roleManager = CreateRoleManager();
        userManager.Setup(item => item.FindByIdAsync(user.Id.ToString())).ReturnsAsync(user);
        userManager.Setup(item => item.GetRolesAsync(user)).ReturnsAsync(new List<string> { "Employee" });
        userManager.Setup(item => item.AddToRoleAsync(user, "Employee")).ReturnsAsync(IdentityResult.Success);
        userManager.Setup(item => item.RemoveFromRoleAsync(user, "Employee")).ReturnsAsync(IdentityResult.Success);
        roleManager.Setup(item => item.FindByNameAsync("Employee")).ReturnsAsync(role);
        var service = new UserRoleService(userManager.Object, roleManager.Object);

        var roles = await service.GetRolesForUserAsync(user.Id);
        await service.AddUserToRoleAsync(user.Id, "Employee");
        await service.RemoveUserFromRoleAsync(user.Id, "Employee");

        Assert.Equal("Employee", Assert.Single(roles));
        userManager.Verify(item => item.AddToRoleAsync(user, "Employee"), Times.Once);
        userManager.Verify(item => item.RemoveFromRoleAsync(user, "Employee"), Times.Once);
    }

    [Fact]
    public async Task UserRoleService_RejectsMissingUserRoleAndIdentityFailure()
    {
        var user = CreateUser();
        var userManager = CreateUserManager();
        var roleManager = CreateRoleManager();
        userManager.Setup(item => item.FindByIdAsync(user.Id.ToString())).ReturnsAsync(user);
        userManager.Setup(item => item.AddToRoleAsync(user, "Employee")).ReturnsAsync(IdentityResult.Failed(
            new IdentityError { Description = "Role assignment failed." }));
        var service = new UserRoleService(userManager.Object, roleManager.Object);

        await Assert.ThrowsAsync<NotFoundException>(() => service.GetRolesForUserAsync(Guid.NewGuid()));
        await Assert.ThrowsAsync<NotFoundException>(() => service.AddUserToRoleAsync(user.Id, "Missing"));
        roleManager.Setup(item => item.FindByNameAsync("Employee")).ReturnsAsync(new ApplicationRole("Employee"));
        var exception = await Assert.ThrowsAsync<DomainException>(() => service.AddUserToRoleAsync(user.Id, "Employee"));
        Assert.Contains("assignment failed", exception.Message);
    }

    private static Mock<RoleManager<ApplicationRole>> CreateRoleManager()
    {
        var store = new Mock<IRoleStore<ApplicationRole>>();
        return new Mock<RoleManager<ApplicationRole>>(
            store.Object,
            Array.Empty<IRoleValidator<ApplicationRole>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            Mock.Of<ILogger<RoleManager<ApplicationRole>>>());
    }

    private static Mock<UserManager<ApplicationUser>> CreateUserManager()
    {
        var store = new Mock<IUserStore<ApplicationUser>>();
        return new Mock<UserManager<ApplicationUser>>(
            store.Object,
            Options.Create(new IdentityOptions()),
            Mock.Of<IPasswordHasher<ApplicationUser>>(),
            Array.Empty<IUserValidator<ApplicationUser>>(),
            Array.Empty<IPasswordValidator<ApplicationUser>>(),
            new UpperInvariantLookupNormalizer(),
            new IdentityErrorDescriber(),
            new ServiceCollection().BuildServiceProvider(),
            Mock.Of<ILogger<UserManager<ApplicationUser>>>());
    }

    private static ApplicationUser CreateUser() => new(
        "Taylor",
        "Morgan",
        Guid.NewGuid(),
        "taylor@example.test")
    {
        Id = Guid.NewGuid(),
        UserName = "taylor@example.test"
    };
}
