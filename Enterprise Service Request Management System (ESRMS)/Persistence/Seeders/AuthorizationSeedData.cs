using Enterprise_Service_Request_Management_System__ESRMS_.Authorization;
using Enterprise_Service_Request_Management_System__ESRMS_.Models.Constants;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Persistence.Seeders
{
    public static class AuthorizationSeedData
    {
        public static readonly IReadOnlyDictionary<string, string[]> RolePermissions =
            new Dictionary<string, string[]>
            {
                [RoleNames.Employee] =
            [
                Permissions.Requests.Read,
                Permissions.Requests.Create,
                Permissions.Requests.Comment
            ],

                [RoleNames.SupportOfficer] =
            [
                Permissions.Requests.Read,
                Permissions.Requests.Assign,
                Permissions.Requests.ChangeStatus,
                Permissions.Requests.Comment
            ],

                [RoleNames.Manager] =
            [
                Permissions.Requests.Create,
                Permissions.Requests.Comment,
                Permissions.Requests.Read,
                Permissions.Administration.ManageDepartments,
                Permissions.Administration.ManageRoles,
            ],

                [RoleNames.Administrator] =
            [
                Permissions.Requests.Read,
                Permissions.Requests.Create,
                Permissions.Requests.Assign,
                Permissions.Requests.ChangeStatus,
                Permissions.Requests.Comment,
                Permissions.Administration.ManageUsers,
                Permissions.Administration.ManageRoles,
                Permissions.Administration.ManageDepartments,
                Permissions.Administration.ManageCategories
            ]
            };
    }
}
