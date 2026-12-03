using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Constants;
using Enterprise_Service_Request_Management_System__ESRMS_.Persistence.Seeders;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Tests.Authorization;

public sealed class AuthorizationSeedDataTests
{
    [Fact]
    public void RolePermissions_ContainsEveryBuiltInRole()
    {
        Assert.Equal(
            new[]
            {
                RoleNames.Employee,
                RoleNames.SupportOfficer,
                RoleNames.Manager,
                RoleNames.Administrator
            }.OrderBy(name => name),
            AuthorizationSeedData.RolePermissions.Keys.OrderBy(name => name));
    }

    [Fact]
    public void AdministratorHasAllPermissionsWhileEmployeeDoesNotHaveAdministrationAccess()
    {
        var administratorPermissions = AuthorizationSeedData.RolePermissions[RoleNames.Administrator];
        var employeePermissions = AuthorizationSeedData.RolePermissions[RoleNames.Employee];

        Assert.Contains(Permissions.Administration.ManageUsers, administratorPermissions);
        Assert.Contains(Permissions.Administration.ManageRoles, administratorPermissions);
        Assert.Contains(Permissions.Administration.ManageDepartments, administratorPermissions);
        Assert.Contains(Permissions.Administration.ManageCategories, administratorPermissions);
        Assert.Contains(Permissions.Requests.Assign, administratorPermissions);
        Assert.DoesNotContain(Permissions.Administration.ManageUsers, employeePermissions);
        Assert.DoesNotContain(Permissions.Requests.Assign, employeePermissions);
    }
}
