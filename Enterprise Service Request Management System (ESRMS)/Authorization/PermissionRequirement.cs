using Microsoft.AspNetCore.Authorization;

namespace Enterprise_Service_Request_Management_System__ESRMS_.Authorization;

public sealed record PermissionRequirement(string Permission) : IAuthorizationRequirement;
