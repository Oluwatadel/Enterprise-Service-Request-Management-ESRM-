namespace Enterprise_Service_Request_Management_System__ESRMS_.Authorization;

public static class Permissions
{
    public const string PolicyPrefix = "Permission:";
    public const string ClaimType = "permission";

    public static class Requests
    {
        public const string Read = "requests.read";
        public const string Create = "requests.create";
        public const string Assign = "requests.assign";
        public const string ChangeStatus = "requests.change-status";
        public const string Comment = "requests.comment";
    }

    public static class Administration
    {
        public const string ManageUsers = "administration.users.manage";
        public const string ManageRoles = "administration.roles.manage";
        public const string ManageDepartments = "administration.departments.manage";
        public const string ManageCategories = "administration.categories.manage";
    }
}
